using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LPDF.UI.Kit.Helpers
{
    /// <summary>
    /// Helper class for common animation operations.
    /// </summary>
    public static class AnimationHelper
    {
        #region Duration Constants

        /// <summary>
        /// Very fast animation duration (100ms).
        /// </summary>
        public static readonly TimeSpan DurationVeryFast = TimeSpan.FromMilliseconds(100);

        /// <summary>
        /// Fast animation duration (200ms).
        /// </summary>
        public static readonly TimeSpan DurationFast = TimeSpan.FromMilliseconds(200);

        /// <summary>
        /// Normal animation duration (300ms).
        /// </summary>
        public static readonly TimeSpan DurationNormal = TimeSpan.FromMilliseconds(300);

        /// <summary>
        /// Slow animation duration (500ms).
        /// </summary>
        public static readonly TimeSpan DurationSlow = TimeSpan.FromMilliseconds(500);

        /// <summary>
        /// Very slow animation duration (800ms).
        /// </summary>
        public static readonly TimeSpan DurationVerySlow = TimeSpan.FromMilliseconds(800);

        #endregion

        #region Easing Functions

        /// <summary>
        /// Gets a smooth easing function for general use.
        /// </summary>
        public static IEasingFunction SmoothEase => new CubicEase { EasingMode = EasingMode.EaseInOut };

        /// <summary>
        /// Gets a bounce easing function for attention-grabbing animations.
        /// </summary>
        public static IEasingFunction BounceEase => new BounceEase { Bounces = 2, Bounciness = 3 };

        /// <summary>
        /// Gets an elastic easing function for spring-like animations.
        /// </summary>
        public static IEasingFunction ElasticEase => new ElasticEase { Oscillations = 3, Springiness = 3 };

        /// <summary>
        /// Gets an exponential easing function for dramatic transitions.
        /// </summary>
        public static IEasingFunction ExpoEase => new ExponentialEase { Exponent = 5, EasingMode = EasingMode.EaseOut };

        /// <summary>
        /// Gets a back easing function for overshoot animations.
        /// </summary>
        public static IEasingFunction BackEase => new BackEase { Amplitude = 0.5, EasingMode = EasingMode.EaseOut };

        #endregion

        #region Property Animation Methods

        /// <summary>
        /// Creates a double animation for animating dependency properties.
        /// </summary>
        public static DoubleAnimation CreateDoubleAnimation(
            double from,
            double to,
            TimeSpan duration,
            IEasingFunction easing = null,
            bool autoReverse = false)
        {
            return new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = duration,
                EasingFunction = easing ?? SmoothEase,
                AutoReverse = autoReverse,
                FillBehavior = FillBehavior.HoldEnd
            };
        }

        /// <summary>
        /// Animates a dependency property on a target element.
        /// </summary>
        public static void AnimateProperty(
            UIElement target,
            DependencyProperty property,
            double to,
            TimeSpan duration,
            IEasingFunction easing = null,
            bool autoReverse = false)
        {
            if (target == null || property == null)
                return;

            double from = (double)target.GetValue(property);
            var animation = CreateDoubleAnimation(from, to, duration, easing, autoReverse);

            target.BeginAnimation(property, animation);
        }

        /// <summary>
        /// Animates opacity with common parameters.
        /// </summary>
        public static void FadeIn(UIElement element, TimeSpan duration = default, bool autoReverse = false)
        {
            if (element == null) return;

            if (duration == default)
                duration = DurationFast;

            AnimateProperty(element, UIElement.OpacityProperty, 1.0, duration, null, autoReverse);
        }

        /// <summary>
        /// Animates opacity to zero (fade out).
        /// </summary>
        public static void FadeOut(UIElement element, TimeSpan duration = default, bool autoReverse = false)
        {
            if (element == null) return;

            if (duration == default)
                duration = DurationFast;

            AnimateProperty(element, UIElement.OpacityProperty, 0.0, duration, null, autoReverse);
        }

        /// <summary>
        /// Animates width change.
        /// </summary>
        public static void AnimateWidth(FrameworkElement element, double to, TimeSpan duration = default)
        {
            if (element == null) return;

            if (duration == default)
                duration = DurationNormal;

            AnimateProperty(element, FrameworkElement.WidthProperty, to, duration);
        }

        /// <summary>
        /// Animates height change.
        /// </summary>
        public static void AnimateHeight(FrameworkElement element, double to, TimeSpan duration = default)
        {
            if (element == null) return;

            if (duration == default)
                duration = DurationNormal;

            AnimateProperty(element, FrameworkElement.HeightProperty, to, duration);
        }

        #endregion

        #region Storyboard Helpers

        /// <summary>
        /// Creates a storyboard with common settings.
        /// </summary>
        public static Storyboard CreateStoryboard(params Timeline[] animations)
        {
            var storyboard = new Storyboard();
            foreach (var animation in animations)
            {
                storyboard.Children.Add(animation);
            }
            return storyboard;
        }

        /// <summary>
        /// Creates a parallel storyboard (all animations run simultaneously).
        /// </summary>
        public static Storyboard CreateParallelStoryboard(params Timeline[] animations)
        {
            return CreateStoryboard(animations);
        }

        /// <summary>
        /// Creates a sequential storyboard (animations run one after another).
        /// </summary>
        public static Storyboard CreateSequentialStoryboard(params Timeline[] animations)
        {
            var storyboard = new Storyboard();
            TimeSpan currentTime = TimeSpan.Zero;

            foreach (var animation in animations)
            {
                animation.BeginTime = currentTime;
                storyboard.Children.Add(animation);
                currentTime = currentTime + (animation.Duration.HasTimeSpan ? animation.Duration.TimeSpan : TimeSpan.Zero);
            }

            return storyboard;
        }

        /// <summary>
        /// Creates a scale animation for transforming elements.
        /// </summary>
        public static Storyboard CreateScaleAnimation(
            UIElement target,
            double fromScale,
            double toScale,
            TimeSpan duration,
            IEasingFunction easing = null)
        {
            var scaleX = CreateDoubleAnimation(fromScale, toScale, duration, easing);
            var scaleY = CreateDoubleAnimation(fromScale, toScale, duration, easing);

            Storyboard.SetTarget(scaleX, target);
            Storyboard.SetTarget(scaleY, target);

            Storyboard.SetTargetProperty(scaleX, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleX)"));
            Storyboard.SetTargetProperty(scaleY, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleY)"));

            return CreateStoryboard(scaleX, scaleY);
        }

        #endregion

        #region Common Animation Patterns

        /// <summary>
        /// Creates a "pop in" animation (scale from 0 to 1 with fade in).
        /// </summary>
        public static Storyboard CreatePopInAnimation(UIElement target, TimeSpan duration = default)
        {
            if (duration == default)
                duration = DurationNormal;

            var fade = CreateDoubleAnimation(0, 1, duration, ElasticEase);
            var scale = CreateDoubleAnimation(0, 1, duration, ElasticEase);

            Storyboard.SetTarget(fade, target);
            Storyboard.SetTarget(scale, target);

            Storyboard.SetTargetProperty(fade, new PropertyPath(UIElement.OpacityProperty));
            Storyboard.SetTargetProperty(scale, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleX)"));

            // Create additional scale animation for Y axis
            var scaleY = CreateDoubleAnimation(0, 1, duration, ElasticEase);
            Storyboard.SetTarget(scaleY, target);
            Storyboard.SetTargetProperty(scaleY, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleY)"));

            return CreateStoryboard(fade, scale, scaleY);
        }

        /// <summary>
        /// Creates a "slide in" animation from specified direction.
        /// </summary>
        public static Storyboard CreateSlideInAnimation(
            UIElement target,
            SlideDirection direction = SlideDirection.Left,
            TimeSpan duration = default)
        {
            if (duration == default)
                duration = DurationNormal;

            var fade = CreateDoubleAnimation(0, 1, duration, SmoothEase);
            Storyboard.SetTarget(fade, target);
            Storyboard.SetTargetProperty(fade, new PropertyPath(UIElement.OpacityProperty));

            DoubleAnimation translate = null;
            switch (direction)
            {
                case SlideDirection.Left:
                    translate = CreateDoubleAnimation(-50, 0, duration, SmoothEase);
                    Storyboard.SetTargetProperty(translate, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
                    break;
                case SlideDirection.Right:
                    translate = CreateDoubleAnimation(50, 0, duration, SmoothEase);
                    Storyboard.SetTargetProperty(translate, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
                    break;
                case SlideDirection.Top:
                    translate = CreateDoubleAnimation(-50, 0, duration, SmoothEase);
                    Storyboard.SetTargetProperty(translate, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.Y)"));
                    break;
                case SlideDirection.Bottom:
                    translate = CreateDoubleAnimation(50, 0, duration, SmoothEase);
                    Storyboard.SetTargetProperty(translate, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.Y)"));
                    break;
            }

            if (translate != null)
            {
                Storyboard.SetTarget(translate, target);
                return CreateStoryboard(fade, translate);
            }

            return CreateStoryboard(fade);
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Ensures the element has the correct render transform for animations.
        /// </summary>
        public static void EnsureRenderTransform(UIElement element)
        {
            if (element == null)
                return;

            if (element.RenderTransform == null || !(element.RenderTransform is TransformGroup))
            {
                var group = new TransformGroup();
                group.Children.Add(new ScaleTransform(1, 1));
                group.Children.Add(new TranslateTransform());
                element.RenderTransform = group;
                element.RenderTransformOrigin = new Point(0.5, 0.5);
            }
        }

        /// <summary>
        /// Gets the recommended animation duration based on the distance of change.
        /// </summary>
        public static TimeSpan GetAnimationDuration(double distance, double maxDistance = 1000)
        {
            double ratio = Math.Abs(distance) / maxDistance;
            return TimeSpan.FromMilliseconds(DurationVeryFast.TotalMilliseconds + (DurationNormal.TotalMilliseconds - DurationVeryFast.TotalMilliseconds) * ratio);
        }

        #endregion
    }

    #region Supporting Enums

    /// <summary>
    /// Defines slide directions for slide animations.
    /// </summary>
    public enum SlideDirection
    {
        Left,
        Right,
        Top,
        Bottom
    }

    #endregion
}
