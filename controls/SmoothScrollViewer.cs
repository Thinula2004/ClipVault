using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace ClipVault.Controls
{
    public class SmoothScrollViewer : ScrollViewer
    {
        public static readonly DependencyProperty AnimatedOffsetProperty =
            DependencyProperty.Register(
                nameof(AnimatedOffset),
                typeof(double),
                typeof(SmoothScrollViewer),
                new PropertyMetadata(0.0, OnAnimatedOffsetChanged));

        public static readonly DependencyProperty WheelStepProperty =
            DependencyProperty.Register(
                nameof(WheelStep),
                typeof(double),
                typeof(SmoothScrollViewer),
                new PropertyMetadata(72.0));

        /// <summary>Pixels scrolled per mouse-wheel notch.</summary>
        public double WheelStep
        {
            get => (double)GetValue(WheelStepProperty);
            set => SetValue(WheelStepProperty, value);
        }

        public double AnimatedOffset
        {
            get => (double)GetValue(AnimatedOffsetProperty);
            set => SetValue(AnimatedOffsetProperty, value);
        }

        private double targetOffset;
        private bool isAnimating;
        private DoubleAnimation? currentAnimation;

        private static void OnAnimatedOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((SmoothScrollViewer)d).ScrollToVerticalOffset((double)e.NewValue);
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            if (ScrollableHeight <= 0)
            {
                base.OnMouseWheel(e);
                return;
            }

            double start = isAnimating ? targetOffset : VerticalOffset;
            targetOffset = Math.Clamp(start - (e.Delta / 120.0) * WheelStep, 0, ScrollableHeight);

            var animation = new DoubleAnimation
            {
                From = VerticalOffset,
                To = targetOffset,
                Duration = TimeSpan.FromMilliseconds(260),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.HoldEnd
            };

            animation.Completed += (_, _) =>
            {
                if (!ReferenceEquals(currentAnimation, animation))
                {
                    return;
                }

                isAnimating = false;
                currentAnimation = null;
                double final = targetOffset;
                BeginAnimation(AnimatedOffsetProperty, null);
                AnimatedOffset = final;
            };

            currentAnimation = animation;
            isAnimating = true;
            BeginAnimation(AnimatedOffsetProperty, animation);

            e.Handled = true;
        }
    }
}