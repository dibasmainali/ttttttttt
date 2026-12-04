using System.Windows.Media;
using System.Windows.Media.Animation;
using HelixToolkit.Wpf;

namespace ASEStarChartVisualiser.Visualisation;

/// <summary>
/// Adds a gentle twinkle to the star billboards.
/// </summary>
/// <remarks>
/// The base star groups pulse their font size, while the sparkle groups animate
/// the opacity of a translucent brush. Different start times per group prevent
/// the whole sky from pulsing in lockstep. The effect is deliberately subtle:
/// large changes would look like a loading animation rather than a night sky.
/// </remarks>
public static class StarTwinkleAnimator
{
    private const double MinimumFontSize = 12.0;
    private const double MaximumFontSize = 15.5;
    private const double BaseDurationSeconds = 1.5;
    private const double DurationStepSeconds = 0.22;
    private const double StartDelayMilliseconds = 140.0;
    private const double SparkleMinimumOpacity = 0.15;
    private const double SparkleMaximumOpacity = 1.0;

    /// <summary>
    /// Starts or stops the twinkle animation for the supplied star scene.
    /// </summary>
    /// <param name="scene">The base and sparkle groups to animate.</param>
    /// <param name="enabled">
    /// When <c>true</c>, the base groups breathe and the sparkle layer pulses.
    /// When <c>false</c>, all animations are removed and the sparkle layer is
    /// hidden.
    /// </param>
    public static void Apply(StarBillboardScene scene, bool enabled)
    {
        ArgumentNullException.ThrowIfNull(scene);

        AnimateBaseGroups(scene.BaseGroups, enabled);
        AnimateSparkleGroups(scene.SparkleGroups, enabled);
    }

    /// <summary>
    /// Applies a slow font-size pulse to the main star groups.
    /// </summary>
    private static void AnimateBaseGroups(
        IReadOnlyList<BillboardTextGroupVisual3D> groups,
        bool enabled)
    {
        int index = 0;
        foreach (BillboardTextGroupVisual3D group in groups)
        {
            group.BeginAnimation(
                BillboardTextGroupVisual3D.FontSizeProperty,
                null);

            if (enabled)
            {
                var animation = new DoubleAnimation
                {
                    From = MinimumFontSize,
                    To = MaximumFontSize,
                    Duration = TimeSpan.FromSeconds(
                        BaseDurationSeconds + ((index % 3) * DurationStepSeconds)),
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever,
                    BeginTime = TimeSpan.FromMilliseconds(
                        index * StartDelayMilliseconds),
                    EasingFunction = new SineEase
                    {
                        EasingMode = EasingMode.EaseInOut
                    }
                };

                group.BeginAnimation(
                    BillboardTextGroupVisual3D.FontSizeProperty,
                    animation);
            }

            index++;
        }
    }

    /// <summary>
    /// Pulses the translucency of the sparkle overlay groups.
    /// </summary>
    private static void AnimateSparkleGroups(
        IReadOnlyList<BillboardTextGroupVisual3D> groups,
        bool enabled)
    {
        int index = 0;
        foreach (BillboardTextGroupVisual3D group in groups)
        {
            // The sparkle brush is deliberately not frozen so its opacity can
            // be animated. If the brush is not a SolidColorBrush, there is
            // nothing safe to animate and the group is left alone.
            if (group.Foreground is not SolidColorBrush brush)
            {
                index++;
                continue;
            }

            brush.BeginAnimation(Brush.OpacityProperty, null);

            if (!enabled)
            {
                brush.Opacity = 0.0;
                index++;
                continue;
            }

            brush.Opacity = SparkleMinimumOpacity;

            var animation = new DoubleAnimation
            {
                From = SparkleMinimumOpacity,
                To = SparkleMaximumOpacity,
                Duration = TimeSpan.FromSeconds(
                    0.9 + ((index % 4) * 0.18)),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                BeginTime = TimeSpan.FromMilliseconds(
                    index * StartDelayMilliseconds),
                EasingFunction = new SineEase
                {
                    EasingMode = EasingMode.EaseInOut
                }
            };

            brush.BeginAnimation(Brush.OpacityProperty, animation);
            index++;
        }
    }
}
