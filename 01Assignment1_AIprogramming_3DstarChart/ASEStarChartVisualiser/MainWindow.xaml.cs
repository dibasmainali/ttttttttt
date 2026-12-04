using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using ASEStarChart2026.Models;
using ASEStarChart2026.Services;
using ASEStarChartVisualiser.Services;
using ASEStarChartVisualiser.Visualisation;
using HelixToolkit.Wpf;

namespace ASEStarChartVisualiser;

/// <summary>
/// Feature 2 window: loads the Feature 1 star catalogue and shows it as a
/// navigable 3D point cloud with spectral colours and labels.
/// </summary>
/// <remarks>
/// The window is intentionally concerned with WPF only. Parsing, naming,
/// spectral grouping, and label selection all live in the
/// <c>ASEStarChart2026</c> core project so they can be unit tested.
/// </remarks>
public partial class MainWindow : Window
{
    /// <summary>
    /// The assignment requires at least 2,000 real stars.
    /// </summary>
    private const int MinimumStarCount = 2_000;

    /// <summary>
    /// The maximum number of unnamed stars that receive a text label. Named
    /// stars are always labelled. Keeping this limit low stops the chart from
    /// turning into a wall of text.
    /// </summary>
    private const int MaximumUnnamedLabels = 20;

    /// <summary>
    /// The on-screen height of a star label in world units. Roughly one unit
    /// keeps the text readable at the initial zoom level.
    /// </summary>
    private const double LabelHeight = 0.48;

    /// <summary>
    /// A world-space offset that moves a label clear of its star glyph. Without
    /// this separation the star and the first letters of the label overlap.
    /// </summary>
    private const double LabelOffsetLy = 0.8;

    private readonly StarLabelSelector _labelSelector = new();
    private readonly CameraNavigationService _cameraNavigation = new();

    // Only the visuals created by this window are tracked here. Clearing the
    // whole viewport would also remove Helix's coordinate system and view cube,
    // because the control owns those visuals too.
    private readonly List<Visual3D> _sceneVisuals = new();

    private IReadOnlyList<Star> _stars = Array.Empty<Star>();
    private IReadOnlyList<Star> _visibleStars = Array.Empty<Star>();
    private Star? _selectedStar;
    private bool _isUpdatingSelection;

    // The fitted home view is captured after the first ZoomExtents call. Reset
    // View animates back to this exact camera instead of snapping.
    private Point3D _homePosition = new(0, 0, 40);
    private Vector3D _homeLookDirection = new(0, 0, -1);
    private Vector3D _homeUpDirection = new(0, 1, 0);
    private double _homeFieldOfView = 50;
    private bool _hasHomeView;
    private int _cameraAnimationVersion;

    // Zoom is driven by a continuously updated target rather than a new WPF
    // animation on every wheel/key event. The timer eases the camera toward the
    // target at display refresh speed, so fast zooming stays smooth.
    private readonly DispatcherTimer _zoomTimer = new();
    private bool _hasZoomTarget;
    private Point3D _zoomTargetPosition;
    private Vector3D _zoomTargetLookDirection;

    /// <summary>
    /// Creates the window and lets WPF build the controls declared in XAML.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        // The legend and the star point clouds both take their colours from
        // SpectralColourMapper, so the key can never disagree with the chart.
        SpectralLegend.ItemsSource = SpectralColourMapper.CreateLegendItems();

        _zoomTimer.Interval = TimeSpan.FromMilliseconds(16);
        _zoomTimer.Tick += ZoomTimer_Tick;
    }

    /// <summary>
    /// Configures the mouse gestures, then loads the catalogue on a background
    /// thread so the window stays responsive while the CSV is read.
    /// </summary>
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        ConfigureMouseNavigation();

        string cataloguePath = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "bigstarchart.csv");

        try
        {
            CatalogueStatus.Text = "Reading star catalogue...";
            StatusMessage.Text = "Reading the HYG catalogue...";

            // StarLoader enforces the 2,000-star minimum and throws a clear
            // exception when the file is missing, unreadable, or malformed.
            StarCollection catalogue = await Task.Run(
                () => new StarLoader().LoadStars(cataloguePath, MinimumStarCount));

            _stars = catalogue.Stars.ToList();
            RenderScene();
            MainViewport.ZoomExtents();
            CaptureHomeView();

            CatalogueStatus.Text = catalogue.SkippedRows == 0
                ? $"{catalogue.Count:N0} stars loaded"
                : $"{catalogue.Count:N0} stars loaded · {catalogue.SkippedRows:N0} rows skipped";
        }
        catch (FileNotFoundException ex)
        {
            ShowCatalogueError(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowCatalogueError($"The catalogue cannot be read: {ex.Message}");
        }
        catch (IOException ex)
        {
            ShowCatalogueError($"The catalogue could not be read: {ex.Message}");
        }
        catch (FormatException ex)
        {
            ShowCatalogueError($"The catalogue format is invalid: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            ShowCatalogueError(ex.Message);
        }
        catch (Exception ex)
        {
            // A last line of defence: the window must never close because a
            // catalogue load failed in an unexpected way.
            ShowCatalogueError($"The star catalogue could not be loaded: {ex.Message}");
        }
    }

    /// <summary>
    /// Connects mouse gestures to Helix's built-in navigation. Mouse-wheel zoom
    /// is enabled by Helix by default, so only the drag gestures are set here.
    /// </summary>
    private void ConfigureMouseNavigation()
    {
        MainViewport.RotateGesture =
            new MouseGesture(MouseAction.LeftClick, ModifierKeys.Control);
        MainViewport.PanGesture =
            new MouseGesture(MouseAction.LeftClick, ModifierKeys.Shift);
        MainViewport.ZoomGesture =
            new MouseGesture(MouseAction.LeftClick, ModifierKeys.Alt);
    }

    /// <summary>
    /// Rebuilds the 3D scene from the loaded catalogue and the current display
    /// options.
    /// </summary>
    private void RenderScene()
    {
        if (_stars.Count == 0)
        {
            return;
        }

        ClearSceneVisuals();
        AddAmbientLight();

        // Requirement 5: the unnamed-star filter is switchable. When the box is
        // cleared only the 88 stars with proper names remain visible.
        bool includeUnnamed = ShowUnnamedCheckBox.IsChecked == true;
        _visibleStars = _stars
            .Where(star => includeUnnamed || star.HasProperName)
            .ToList();

        // Requirement 2 and 4: one star-shaped billboard group per spectral
        // colour. The scene keeps the base stars and a smaller sparkle overlay
        // so the twinkle can be switched off without rebuilding the field.
        StarBillboardScene scene = StarPointCloudBuilder.Build(_visibleStars);

        foreach (BillboardTextGroupVisual3D group in scene.BaseGroups)
        {
            AddSceneVisual(group);
        }

        foreach (BillboardTextGroupVisual3D group in scene.SparkleGroups)
        {
            AddSceneVisual(group);
        }

        // A gentle, optional twinkle makes the field feel alive. It is a
        // presentation effect only; the star positions are unchanged.
        StarTwinkleAnimator.Apply(
            scene,
            ShowTwinkleCheckBox.IsChecked == true);

        // Requirement 3: add readable names for the selected stars. Unnamed
        // labels are optional because they can make a dense field unreadable.
        bool showLabels = ShowLabelsCheckBox.IsChecked == true;
        int unnamedLabelLimit = ShowUnnamedLabelsCheckBox.IsChecked == true
            ? MaximumUnnamedLabels
            : 0;
        IReadOnlyList<Star> labelledStars = _labelSelector.SelectLabels(
            _visibleStars,
            showLabels,
            unnamedLabelLimit);

        AddLabels(labelledStars);

        CatalogueCountText.Text = $"{_visibleStars.Count:N0} matching stars";
        UpdateCatalogueList();
        EnsureSelectedStar();
        StatusMessage.Text =
            $"{_visibleStars.Count:N0} visible · {labelledStars.Count:N0} labels";
    }

    /// <summary>
    /// Refreshes the catalogue list so it matches the current display filter.
    /// </summary>
    private void UpdateCatalogueList()
    {
        List<Star> ordered = _visibleStars
            .OrderBy(star => star.DistanceLy)
            .ThenBy(star => star.Id)
            .ToList();

        _isUpdatingSelection = true;
        try
        {
            CatalogueList.ItemsSource = ordered;
        }
        finally
        {
            _isUpdatingSelection = false;
        }
    }

    /// <summary>
    /// Keeps a sensible selected star after the filter changes. Sol is preferred
    /// when available, otherwise the nearest named star, otherwise the nearest
    /// visible star.
    /// </summary>
    private void EnsureSelectedStar()
    {
        Star? selected = _selectedStar is not null
            && _visibleStars.Any(star => star.Id == _selectedStar.Id)
                ? _selectedStar
                : _visibleStars.FirstOrDefault(star => star.Id == 0)
                    ?? _visibleStars.FirstOrDefault(star => star.HasProperName)
                    ?? _visibleStars.FirstOrDefault();

        SetSelectedStar(selected, updateCatalogueSelection: true);
    }

    /// <summary>
    /// Updates the selected-star details. Feature 2 does not include nearest-star
    /// navigation; that belongs to Feature 3.
    /// </summary>
    private void SetSelectedStar(Star? star, bool updateCatalogueSelection)
    {
        _selectedStar = star;

        if (star is null)
        {
            SelectedStarName.Text = "Select a star";
            SelectedCatalogueText.Text = "CATALOGUE  —";
            SelectedSpectrumText.Text = "SPECTRUM  —";
            SelectedDistanceText.Text = "DISTANCE  —";
            SelectedMagnitudeText.Text = "MAGNITUDE  —";
            SelectedPositionText.Text = "POSITION  —";
            SelectedRegionText.Text = "REGION  —";
            return;
        }

        SelectedStarName.Text = star.DisplayName;
        SelectedCatalogueText.Text = $"CATALOGUE  {star.CatalogueName}";
        SelectedSpectrumText.Text = $"SPECTRUM  {DisplayOrUnknown(star.SpectralClass)}";
        SelectedDistanceText.Text = $"DISTANCE  {star.DistanceLy:F2} light-years";
        SelectedMagnitudeText.Text = $"MAGNITUDE  {star.Magnitude:F2}";
        SelectedPositionText.Text =
            $"POSITION  X {star.X:F2}   Y {star.Y:F2}   Z {star.Z:F2} ly";
        SelectedRegionText.Text = $"REGION  {DisplayOrUnknown(star.Constellation)}";

        if (!updateCatalogueSelection)
        {
            return;
        }

        _isUpdatingSelection = true;
        try
        {
            CatalogueList.SelectedItem = star;
        }
        finally
        {
            _isUpdatingSelection = false;
        }
    }

    /// <summary>
    /// Handles a selection in the catalogue list without triggering a fly-to
    /// animation; Feature 2 is visualisation only.
    /// </summary>
    private void CatalogueList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isUpdatingSelection)
        {
            return;
        }

        if (CatalogueList.SelectedItem is Star star)
        {
            SetSelectedStar(star, updateCatalogueSelection: false);
        }
    }

    /// <summary>
    /// Returns a readable value for optional catalogue text.
    /// </summary>
    private static string DisplayOrUnknown(string value) =>
        string.IsNullOrWhiteSpace(value) ? "Unknown" : value;

    /// <summary>
    /// Adds a soft ambient light so any lit model added later is visible. Point
    /// clouds and screen-space labels do not need lighting themselves.
    /// </summary>
    private void AddAmbientLight()
    {
        AddSceneVisual(new ModelVisual3D
        {
            Content = new Model3DGroup
            {
                Children = new Model3DCollection
                {
                    new AmbientLight(Colors.White)
                }
            }
        });
    }

    /// <summary>
    /// Creates one screen-facing text label for each selected star.
    /// </summary>
    /// <param name="stars">The stars chosen by <see cref="StarLabelSelector"/>.</param>
    private void AddLabels(IReadOnlyList<Star> stars)
    {
        if (stars.Count == 0)
        {
            return;
        }

        var labels = new ModelVisual3D();
        foreach (Star star in stars)
        {
            // BillboardTextVisual3D always faces the camera, so names stay
            // readable while the user rotates the chart.
            labels.Children.Add(new BillboardTextVisual3D
            {
                Text = star.DisplayName,
                Position = new Point3D(
                    star.X + LabelOffsetLy,
                    star.Y + LabelOffsetLy,
                    star.Z),
                Height = LabelHeight,
                FontSize = 9.0,
                Foreground = Brushes.LightCyan,
                Background = new SolidColorBrush(Color.FromArgb(155, 6, 12, 22)),
                Padding = new Thickness(2, 1, 2, 1),
                FontFamily = new FontFamily("Segoe UI")
            });
        }

        AddSceneVisual(labels);
    }

    /// <summary>
    /// Removes only the visuals created by this window, leaving Helix's
    /// coordinate system and view cube in place.
    /// </summary>
    private void ClearSceneVisuals()
    {
        foreach (Visual3D visual in _sceneVisuals)
        {
            MainViewport.Children.Remove(visual);
        }

        _sceneVisuals.Clear();
    }

    /// <summary>
    /// Adds one scene visual and remembers it so the next rebuild can remove it.
    /// </summary>
    /// <param name="visual">The visual to add to the viewport.</param>
    private void AddSceneVisual(Visual3D visual)
    {
        MainViewport.Children.Add(visual);
        _sceneVisuals.Add(visual);
    }

    /// <summary>
    /// Re-renders the scene when either display checkbox changes.
    /// </summary>
    private void DisplayOptions_Changed(object sender, RoutedEventArgs e)
    {
        // The Checked event can fire while XAML is still being initialised,
        // before any stars exist.
        if (_stars.Count == 0)
        {
            return;
        }

        RenderScene();
    }

    /// <summary>
    /// Fits the whole star field back into the viewport.
    /// </summary>
    private void ResetViewButton_Click(object sender, RoutedEventArgs e)
    {
        ResetView();
    }

    /// <summary>
    /// Smoothly returns the camera to the fitted home view captured after the
    /// initial load. If the home view is not available yet, it falls back to the
    /// explicit initial camera and a fit.
    /// </summary>
    private void ResetView()
    {
        StopZoomAnimation();

        if (!_hasHomeView || MainViewport.Camera is not PerspectiveCamera)
        {
            MainViewport.ResetCamera();

            if (MainViewport.Camera is PerspectiveCamera fallbackCamera)
            {
                fallbackCamera.Position = new Point3D(0, 0, 40);
                fallbackCamera.LookDirection = new Vector3D(0, 0, -1);
                fallbackCamera.UpDirection = new Vector3D(0, 1, 0);
                fallbackCamera.FieldOfView = 50;
            }

            MainViewport.ZoomExtents();
            CaptureHomeView();
            StatusMessage.Text = "View reset";
            return;
        }

        StatusMessage.Text = "Returning to home view...";
        AnimateCamera(
            _homePosition,
            _homeLookDirection,
            _homeUpDirection,
            _homeFieldOfView,
            TimeSpan.FromMilliseconds(650),
            "View reset");
    }

    /// <summary>
    /// Captures the current camera as the home view after the initial fit.
    /// </summary>
    private void CaptureHomeView()
    {
        if (MainViewport.Camera is not PerspectiveCamera camera)
        {
            return;
        }

        _homePosition = camera.Position;
        _homeLookDirection = camera.LookDirection;
        _homeUpDirection = camera.UpDirection;
        _homeFieldOfView = camera.FieldOfView;
        _hasHomeView = true;
    }

    /// <summary>
    /// Animates the camera to a new position, look direction, up vector, and
    /// field of view. A version token prevents an older completion handler from
    /// overwriting a newer animation.
    /// </summary>
    private void AnimateCamera(
        Point3D position,
        Vector3D lookDirection,
        Vector3D upDirection,
        double fieldOfView,
        TimeSpan duration,
        string? completionMessage = null)
    {
        if (MainViewport.Camera is not PerspectiveCamera camera)
        {
            return;
        }

        int version = ++_cameraAnimationVersion;

        // Capture the current animated values before clearing the old
        // animations. Reading after clearing would snap to the base values and
        // create a visible jump when the user zooms rapidly.
        Point3D startPosition = camera.Position;
        Vector3D startLookDirection = camera.LookDirection;
        Vector3D startUpDirection = camera.UpDirection;
        double startFieldOfView = camera.FieldOfView;

        // Clear any animation already running so the new animation starts from
        // the camera's current on-screen state.
        camera.BeginAnimation(PerspectiveCamera.PositionProperty, null);
        camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, null);
        camera.BeginAnimation(PerspectiveCamera.UpDirectionProperty, null);
        camera.BeginAnimation(PerspectiveCamera.FieldOfViewProperty, null);

        var easing = new CubicEase { EasingMode = EasingMode.EaseInOut };
        var durationValue = new Duration(duration);

        var positionAnimation = new Point3DAnimation
        {
            From = startPosition,
            To = position,
            Duration = durationValue,
            EasingFunction = easing
        };
        var lookAnimation = new Vector3DAnimation
        {
            From = startLookDirection,
            To = lookDirection,
            Duration = durationValue,
            EasingFunction = easing
        };
        var upAnimation = new Vector3DAnimation
        {
            From = startUpDirection,
            To = upDirection,
            Duration = durationValue,
            EasingFunction = easing
        };
        var fieldOfViewAnimation = new DoubleAnimation
        {
            From = startFieldOfView,
            To = fieldOfView,
            Duration = durationValue,
            EasingFunction = easing
        };

        positionAnimation.Completed += (_, _) =>
        {
            if (version != _cameraAnimationVersion)
            {
                return;
            }

            camera.BeginAnimation(PerspectiveCamera.PositionProperty, null);
            camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, null);
            camera.BeginAnimation(PerspectiveCamera.UpDirectionProperty, null);
            camera.BeginAnimation(PerspectiveCamera.FieldOfViewProperty, null);
            camera.Position = position;
            camera.LookDirection = lookDirection;
            camera.UpDirection = upDirection;
            camera.FieldOfView = fieldOfView;

            if (completionMessage is not null)
            {
                StatusMessage.Text = completionMessage;
            }
        };

        camera.BeginAnimation(PerspectiveCamera.PositionProperty, positionAnimation);
        camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, lookAnimation);
        camera.BeginAnimation(PerspectiveCamera.UpDirectionProperty, upAnimation);
        camera.BeginAnimation(PerspectiveCamera.FieldOfViewProperty, fieldOfViewAnimation);
    }

    /// <summary>
    /// Adds a zoom step to the continuous zoom target. Rapid wheel or keyboard
    /// input accumulates on the target, while the timer eases the live camera
    /// toward it at display speed.
    /// </summary>
    private void AnimateZoom(double distanceMultiplier)
    {
        if (MainViewport.Camera is not PerspectiveCamera camera)
        {
            return;
        }

        // A reset animation or a previous camera animation must not fight the
        // zoom timer. Preserve the current visual state before stopping it.
        StopCameraAnimations();

        Point3D startPosition = _hasZoomTarget
            ? _zoomTargetPosition
            : camera.Position;
        Vector3D startLookDirection = _hasZoomTarget
            ? _zoomTargetLookDirection
            : camera.LookDirection;

        if (!_cameraNavigation.TryGetZoomTarget(
                startPosition,
                startLookDirection,
                distanceMultiplier,
                out Point3D position,
                out Vector3D lookDirection))
        {
            return;
        }

        _zoomTargetPosition = position;
        _zoomTargetLookDirection = lookDirection;
        _hasZoomTarget = true;

        if (!_zoomTimer.IsEnabled)
        {
            _zoomTimer.Start();
        }
    }

    /// <summary>
    /// Eases the camera toward the accumulated zoom target once per frame.
    /// </summary>
    private void ZoomTimer_Tick(object? sender, EventArgs e)
    {
        if (MainViewport.Camera is not PerspectiveCamera camera)
        {
            StopZoomAnimation();
            return;
        }

        // Exponential smoothing: move a fraction of the remaining distance each
        // tick. The fraction is intentionally low enough to feel smooth but
        // high enough to reach the target quickly.
        const double smoothing = 0.22;
        Point3D currentPosition = camera.Position;
        Vector3D currentLook = camera.LookDirection;

        var nextPosition = new Point3D(
            currentPosition.X + ((_zoomTargetPosition.X - currentPosition.X) * smoothing),
            currentPosition.Y + ((_zoomTargetPosition.Y - currentPosition.Y) * smoothing),
            currentPosition.Z + ((_zoomTargetPosition.Z - currentPosition.Z) * smoothing));

        Vector3D nextLook = currentLook
            + ((_zoomTargetLookDirection - currentLook) * smoothing);

        camera.Position = nextPosition;
        camera.LookDirection = nextLook;

        double positionError = (_zoomTargetPosition - nextPosition).Length;
        double lookError = (_zoomTargetLookDirection - nextLook).Length;
        if (positionError < 0.02 && lookError < 0.02)
        {
            camera.Position = _zoomTargetPosition;
            camera.LookDirection = _zoomTargetLookDirection;
            StopZoomAnimation();
        }
    }

    /// <summary>
    /// Stops the zoom timer and releases the accumulated target.
    /// </summary>
    private void StopZoomAnimation()
    {
        _zoomTimer.Stop();
        _hasZoomTarget = false;
    }

    /// <summary>
    /// Stops a WPF camera animation while preserving the current visual state.
    /// This lets zoom take over cleanly if the user interacts during Reset View.
    /// </summary>
    private void StopCameraAnimations()
    {
        _cameraAnimationVersion++;

        if (MainViewport.Camera is not PerspectiveCamera camera)
        {
            return;
        }

        Point3D position = camera.Position;
        Vector3D lookDirection = camera.LookDirection;
        Vector3D upDirection = camera.UpDirection;
        double fieldOfView = camera.FieldOfView;

        camera.BeginAnimation(PerspectiveCamera.PositionProperty, null);
        camera.BeginAnimation(PerspectiveCamera.LookDirectionProperty, null);
        camera.BeginAnimation(PerspectiveCamera.UpDirectionProperty, null);
        camera.BeginAnimation(PerspectiveCamera.FieldOfViewProperty, null);

        camera.Position = position;
        camera.LookDirection = lookDirection;
        camera.UpDirection = upDirection;
        camera.FieldOfView = fieldOfView;
    }

    /// <summary>
    /// Stops any camera animation when the user starts a mouse gesture, so a
    /// rotate or pan drag does not fight an in-progress reset/zoom.
    /// </summary>
    private void MainViewport_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        StopZoomAnimation();
        StopCameraAnimations();
    }

    /// <summary>
    /// Applies keyboard navigation. Arrow keys scan, WASD-style keys move, and
    /// plus/minus zoom. Home resets the view.
    /// </summary>
    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // Do not steal keys while the user is typing in a text box. There is no
        // text box in Feature 2, but this keeps the window safe to extend.
        if (Keyboard.FocusedElement is TextBox or PasswordBox)
        {
            return;
        }

        if (e.Key == Key.Home)
        {
            ResetView();
            e.Handled = true;
            return;
        }

        if (e.Key is Key.Add or Key.OemPlus)
        {
            AnimateZoom(CameraNavigationService.ZoomInFactor);
            e.Handled = true;
            return;
        }

        if (e.Key is Key.Subtract or Key.OemMinus)
        {
            AnimateZoom(CameraNavigationService.ZoomOutFactor);
            e.Handled = true;
            return;
        }

        StopZoomAnimation();

        if (MainViewport.Camera is PerspectiveCamera camera
            && _cameraNavigation.TryHandleKey(e.Key, camera))
        {
            e.Handled = true;
        }
    }

    /// <summary>
    /// Stops animation timers when the window closes.
    /// </summary>
    private void Window_Closed(object? sender, EventArgs e)
    {
        StopZoomAnimation();
    }

    /// <summary>
    /// Shows a catalogue problem in the status bar and in a message box, and
    /// leaves the window open instead of crashing.
    /// </summary>
    /// <param name="message">A user-readable description of the problem.</param>
    private void ShowCatalogueError(string message)
    {
        _stars = Array.Empty<Star>();
        _visibleStars = Array.Empty<Star>();
        CatalogueStatus.Text = "Catalogue unavailable";
        StatusMessage.Text = message;
        CatalogueCountText.Text = "No catalogue";

        _isUpdatingSelection = true;
        try
        {
            CatalogueList.ItemsSource = Array.Empty<Star>();
        }
        finally
        {
            _isUpdatingSelection = false;
        }

        SetSelectedStar(null, updateCatalogueSelection: false);

        MessageBox.Show(
            this,
            message,
            "Star catalogue error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }
}
