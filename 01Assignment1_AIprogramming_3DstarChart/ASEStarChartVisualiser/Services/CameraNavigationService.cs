using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace ASEStarChartVisualiser.Services;

/// <summary>
/// Applies keyboard camera movements to a perspective camera.
/// </summary>
/// <remarks>
/// The WPF window owns the viewport and converts key presses into calls on this
/// service. Keeping the geometry here means the camera maths is separate from
/// XAML event handling and uses named constants instead of scattered numbers.
/// The camera moves in its own coordinate frame:
/// forward is the look direction, right is perpendicular to it, and up is the
/// camera's up vector.
/// </remarks>
public sealed class CameraNavigationService
{
    /// <summary>
    /// How far the camera moves for one pan key press, in light-years.
    /// </summary>
    public const double PanStepLy = 2.0;

    /// <summary>
    /// How far the camera rotates for one arrow-key press, in degrees.
    /// </summary>
    public const double RotationDegrees = 5.0;

    /// <summary>
    /// Multiplier that moves the camera closer to its target for zoom in.
    /// </summary>
    public const double ZoomInFactor = 0.9;

    /// <summary>
    /// Multiplier that moves the camera away from its target for zoom out.
    /// </summary>
    public const double ZoomOutFactor = 1.1;

    /// <summary>
    /// The smallest allowed look-direction length. Stopping just above zero
    /// prevents the camera from collapsing onto its target.
    /// </summary>
    public const double MinimumLookDistance = 0.1;

    private const double MinimumAxisLengthSquared = 1e-10;
    private const double ParallelLookAndUpDotProduct = 0.995;

    /// <summary>
    /// Tries to apply the keyboard shortcut represented by <paramref name="key"/>.
    /// </summary>
    /// <param name="key">The key that was pressed.</param>
    /// <param name="camera">The camera to move.</param>
    /// <returns>
    /// <c>true</c> when the key is one of the navigation shortcuts and the
    /// camera was moved; <c>false</c> when the key belongs to something else and
    /// the caller should leave it alone.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="camera"/> is <c>null</c>.
    /// </exception>
    public bool TryHandleKey(Key key, PerspectiveCamera camera)
    {
        ArgumentNullException.ThrowIfNull(camera);

        // Build the camera's local axes once per key press. Normalising copies
        // avoids changing the camera's actual look/up directions here.
        Vector3D forward = camera.LookDirection;
        if (forward.LengthSquared < MinimumAxisLengthSquared)
        {
            return false;
        }

        forward.Normalize();

        Vector3D right = Vector3D.CrossProduct(forward, camera.UpDirection);
        if (right.LengthSquared < MinimumAxisLengthSquared)
        {
            return false;
        }

        right.Normalize();

        Vector3D up = camera.UpDirection;
        up.Normalize();

        switch (key)
        {
            // Scan around the current view, like turning your head.
            case Key.Left:
                Rotate(camera, up, RotationDegrees);
                return true;
            case Key.Right:
                Rotate(camera, up, -RotationDegrees);
                return true;
            case Key.Up:
                Rotate(camera, right, RotationDegrees);
                return true;
            case Key.Down:
                Rotate(camera, right, -RotationDegrees);
                return true;

            // Move the camera through the scene.
            case Key.W:
                Pan(camera, forward * PanStepLy);
                return true;
            case Key.S:
                Pan(camera, -forward * PanStepLy);
                return true;
            case Key.A:
                Pan(camera, -right * PanStepLy);
                return true;
            case Key.D:
                Pan(camera, right * PanStepLy);
                return true;
            case Key.Q:
                Pan(camera, up * PanStepLy);
                return true;
            case Key.E:
                Pan(camera, -up * PanStepLy);
                return true;

            // Both the main-row and numpad plus/minus keys should work.
            case Key.Add:
            case Key.OemPlus:
                Zoom(camera, ZoomInFactor);
                return true;
            case Key.Subtract:
            case Key.OemMinus:
                Zoom(camera, ZoomOutFactor);
                return true;

            default:
                return false;
        }
    }

    /// <summary>
    /// Moves the camera by <paramref name="offset"/> without changing where it
    /// is looking.
    /// </summary>
    /// <param name="camera">The camera to move.</param>
    /// <param name="offset">The movement in world coordinates.</param>
    public void Pan(PerspectiveCamera camera, Vector3D offset)
    {
        ArgumentNullException.ThrowIfNull(camera);
        camera.Position += offset;
    }

    /// <summary>
    /// Zooms towards or away from the point the camera is looking at.
    /// </summary>
    /// <param name="camera">The camera to zoom.</param>
    /// <param name="distanceMultiplier">
    /// A multiplier below one moves closer; a multiplier above one moves away.
    /// </param>
    public void Zoom(PerspectiveCamera camera, double distanceMultiplier)
    {
        ArgumentNullException.ThrowIfNull(camera);

        if (TryGetZoomTarget(camera, distanceMultiplier, out Point3D position, out Vector3D look))
        {
            camera.Position = position;
            camera.LookDirection = look;
        }
    }

    /// <summary>
    /// Calculates the camera position and look direction for a zoom without
    /// changing the camera. The UI uses this to animate the movement smoothly.
    /// </summary>
    /// <param name="camera">The camera to calculate from.</param>
    /// <param name="distanceMultiplier">
    /// A multiplier below one moves closer; a multiplier above one moves away.
    /// </param>
    /// <param name="position">The target camera position.</param>
    /// <param name="lookDirection">The target look direction.</param>
    /// <returns>
    /// <c>true</c> when the camera has a usable look direction; otherwise
    /// <c>false</c> and the camera should not move.
    /// </returns>
    public bool TryGetZoomTarget(
        PerspectiveCamera camera,
        double distanceMultiplier,
        out Point3D position,
        out Vector3D lookDirection)
    {
        ArgumentNullException.ThrowIfNull(camera);

        return TryGetZoomTarget(
            camera.Position,
            camera.LookDirection,
            distanceMultiplier,
            out position,
            out lookDirection);
    }

    /// <summary>
    /// Calculates a zoom target from an explicit position and look direction.
    /// This overload lets the UI accumulate rapid wheel/keyboard zoom requests
    /// against the last requested target rather than the current animated frame.
    /// </summary>
    /// <param name="position">The starting camera position.</param>
    /// <param name="lookDirection">The starting look direction.</param>
    /// <param name="distanceMultiplier">
    /// A multiplier below one moves closer; a multiplier above one moves away.
    /// </param>
    /// <param name="targetPosition">The calculated target position.</param>
    /// <param name="targetLookDirection">The calculated target look direction.</param>
    /// <returns>
    /// <c>true</c> when the look direction is usable; otherwise <c>false</c>.
    /// </returns>
    public bool TryGetZoomTarget(
        Point3D position,
        Vector3D lookDirection,
        double distanceMultiplier,
        out Point3D targetPosition,
        out Vector3D targetLookDirection)
    {
        targetPosition = position;
        targetLookDirection = lookDirection;

        double distance = lookDirection.Length;
        if (distance < MinimumLookDistance)
        {
            return false;
        }

        // Keep the same target point and change how far the camera sits from it.
        Point3D target = position + lookDirection;
        Vector3D direction = lookDirection / distance;
        double newDistance = Math.Max(
            MinimumLookDistance,
            distance * distanceMultiplier);

        targetPosition = target - (direction * newDistance);
        targetLookDirection = direction * newDistance;
        return true;
    }

    /// <summary>
    /// Rotates the camera's look and up directions around an axis.
    /// </summary>
    /// <param name="camera">The camera to rotate.</param>
    /// <param name="axis">The world-space axis to rotate around.</param>
    /// <param name="degrees">The rotation angle in degrees.</param>
    public void Rotate(PerspectiveCamera camera, Vector3D axis, double degrees)
    {
        ArgumentNullException.ThrowIfNull(camera);

        if (axis.LengthSquared < MinimumAxisLengthSquared)
        {
            return;
        }

        Vector3D lookDirection = RotateVector(camera.LookDirection, axis, degrees);
        Vector3D upDirection = RotateVector(camera.UpDirection, axis, degrees);

        // If look and up become nearly parallel the view flips unpredictably,
        // so reject that rotation and keep the previous orientation.
        Vector3D normalizedLook = lookDirection;
        normalizedLook.Normalize();
        Vector3D normalizedUp = upDirection;
        normalizedUp.Normalize();

        if (Math.Abs(Vector3D.DotProduct(normalizedLook, normalizedUp))
            > ParallelLookAndUpDotProduct)
        {
            return;
        }

        camera.LookDirection = lookDirection;
        camera.UpDirection = upDirection;
    }

    /// <summary>
    /// Rotates one vector around an axis using the Rodrigues rotation formula.
    /// </summary>
    private static Vector3D RotateVector(Vector3D vector, Vector3D axis, double degrees)
    {
        axis.Normalize();
        double radians = degrees * Math.PI / 180.0;
        double cosine = Math.Cos(radians);
        double sine = Math.Sin(radians);

        return (vector * cosine)
            + (Vector3D.CrossProduct(axis, vector) * sine)
            + (axis * (Vector3D.DotProduct(axis, vector) * (1 - cosine)));
    }
}
