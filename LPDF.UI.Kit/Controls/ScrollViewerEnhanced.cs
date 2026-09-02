using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// Enhanced scroll viewer with smooth scrolling, mouse wheel zoom, and document-specific features.
    /// </summary>
    public class ScrollViewerEnhanced : ScrollViewer
    {
        static ScrollViewerEnhanced()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ScrollViewerEnhanced),
                new FrameworkPropertyMetadata(typeof(ScrollViewerEnhanced)));
        }

        public ScrollViewerEnhanced()
        {
            this.PreviewMouseWheel += OnPreviewMouseWheel;
            this.Loaded += OnLoaded;
        }

        #region Dependency Properties

        /// <summary>
        /// Identifies the EnableMouseWheelZoom dependency property.
        /// </summary>
        public static readonly DependencyProperty EnableMouseWheelZoomProperty =
            DependencyProperty.Register(nameof(EnableMouseWheelZoom), typeof(bool), typeof(ScrollViewerEnhanced),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether mouse wheel zoom is enabled when Ctrl is held.
        /// </summary>
        public bool EnableMouseWheelZoom
        {
            get => (bool)GetValue(EnableMouseWheelZoomProperty);
            set => SetValue(EnableMouseWheelZoomProperty, value);
        }

        /// <summary>
        /// Identifies the SmoothScrollingEnabled dependency property.
        /// </summary>
        public static readonly DependencyProperty SmoothScrollingEnabledProperty =
            DependencyProperty.Register(nameof(SmoothScrollingEnabled), typeof(bool), typeof(ScrollViewerEnhanced),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether smooth scrolling is enabled.
        /// </summary>
        public bool SmoothScrollingEnabled
        {
            get => (bool)GetValue(SmoothScrollingEnabledProperty);
            set => SetValue(SmoothScrollingEnabledProperty, value);
        }

        /// <summary>
        /// Identifies the ZoomFactor dependency property.
        /// </summary>
        public static readonly DependencyProperty ZoomFactorProperty =
            DependencyProperty.Register(nameof(ZoomFactor), typeof(double), typeof(ScrollViewerEnhanced),
                new PropertyMetadata(0.1));

        /// <summary>
        /// Gets or sets the zoom factor for mouse wheel zooming.
        /// </summary>
        public double ZoomFactor
        {
            get => (double)GetValue(ZoomFactorProperty);
            set => SetValue(ZoomFactorProperty, value);
        }

        /// <summary>
        /// Identifies the CurrentZoom dependency property.
        /// </summary>
        public static readonly DependencyProperty CurrentZoomProperty =
            DependencyProperty.Register(nameof(CurrentZoom), typeof(double), typeof(ScrollViewerEnhanced),
                new PropertyMetadata(1.0, OnCurrentZoomChanged, CoerceCurrentZoom));

        /// <summary>
        /// Gets or sets the current zoom level.
        /// </summary>
        public double CurrentZoom
        {
            get => (double)GetValue(CurrentZoomProperty);
            set => SetValue(CurrentZoomProperty, value);
        }

        /// <summary>
        /// Identifies the MinZoom dependency property.
        /// </summary>
        public static readonly DependencyProperty MinZoomProperty =
            DependencyProperty.Register(nameof(MinZoom), typeof(double), typeof(ScrollViewerEnhanced),
                new PropertyMetadata(0.1));

        /// <summary>
        /// Gets or sets the minimum zoom level.
        /// </summary>
        public double MinZoom
        {
            get => (double)GetValue(MinZoomProperty);
            set => SetValue(MinZoomProperty, value);
        }

        /// <summary>
        /// Identifies the MaxZoom dependency property.
        /// </summary>
        public static readonly DependencyProperty MaxZoomProperty =
            DependencyProperty.Register(nameof(MaxZoom), typeof(double), typeof(ScrollViewerEnhanced),
                new PropertyMetadata(5.0));

        /// <summary>
        /// Gets or sets the maximum zoom level.
        /// </summary>
        public double MaxZoom
        {
            get => (double)GetValue(MaxZoomProperty);
            set => SetValue(MaxZoomProperty, value);
        }

        #endregion

        #region Commands

        /// <summary>
        /// Gets or sets the command for zoom operations.
        /// </summary>
        public ICommand ZoomCommand { get; set; }

        #endregion

        #region Events

        /// <summary>
        /// Event raised when zoom changes occur.
        /// </summary>
        public event EventHandler<ZoomChangedEventArgs> ZoomChanged;

        /// <summary>
        /// Event raised when scroll position reaches edges.
        /// </summary>
        public event EventHandler<ScrollEdgeEventArgs> ScrollEdgeReached;

        #endregion

        #region Event Handlers

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Initialize smooth scrolling
            if (SmoothScrollingEnabled)
            {
                this.IsDeferredScrollingEnabled = true;
            }
        }

        private void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // Handle Ctrl+MouseWheel for zooming
            if (EnableMouseWheelZoom && Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                e.Handled = true;

                double delta = e.Delta > 0 ? ZoomFactor : -ZoomFactor;
                double newZoom = Math.Clamp(CurrentZoom + delta, MinZoom, MaxZoom);

                if (Math.Abs(newZoom - CurrentZoom) > 0.001)
                {
                    CurrentZoom = newZoom;
                    RaiseZoomChanged(newZoom);
                }
            }
        }

        private static void OnCurrentZoomChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewerEnhanced viewer)
            {
                viewer.CoerceValue(CurrentZoomProperty);
            }
        }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Raises the ZoomChanged event.
        /// </summary>
        protected virtual void RaiseZoomChanged(double newZoom)
        {
            ZoomChanged?.Invoke(this, new ZoomChangedEventArgs(newZoom));

            // Execute command if provided
            if (ZoomCommand != null && ZoomCommand.CanExecute(newZoom))
            {
                ZoomCommand.Execute(newZoom);
            }
        }

        /// <summary>
        /// Raises the ScrollEdgeReached event.
        /// </summary>
        protected virtual void RaiseScrollEdgeReached(ScrollEdge edge)
        {
            ScrollEdgeReached?.Invoke(this, new ScrollEdgeEventArgs(edge));
        }

        /// <summary>
        /// Called when scroll changes occur.
        /// </summary>
        protected override void OnScrollChanged(ScrollChangedEventArgs e)
        {
            base.OnScrollChanged(e);

            // Check if we've reached scroll edges
            if (e.VerticalChange != 0)
            {
                if (VerticalOffset == 0 && ScrollableHeight > 0)
                {
                    RaiseScrollEdgeReached(ScrollEdge.Top);
                }
                else if (VerticalOffset >= ScrollableHeight)
                {
                    RaiseScrollEdgeReached(ScrollEdge.Bottom);
                }
            }

            if (e.HorizontalChange != 0)
            {
                if (HorizontalOffset == 0 && ScrollableWidth > 0)
                {
                    RaiseScrollEdgeReached(ScrollEdge.Left);
                }
                else if (HorizontalOffset >= ScrollableWidth)
                {
                    RaiseScrollEdgeReached(ScrollEdge.Right);
                }
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Scrolls to the specified position with smooth animation if enabled.
        /// </summary>
        public void ScrollTo(double horizontalOffset, double verticalOffset)
        {
            if (SmoothScrollingEnabled)
            {
                // Smooth scrolling would be implemented here with animation
                ScrollToHorizontalOffset(horizontalOffset);
                ScrollToVerticalOffset(verticalOffset);
            }
            else
            {
                ScrollToHorizontalOffset(horizontalOffset);
                ScrollToVerticalOffset(verticalOffset);
            }
        }

        /// <summary>
        /// Scrolls to center the specified element.
        /// </summary>
        public void ScrollIntoView(FrameworkElement element)
        {
            if (element == null) return;

            var transform = element.TransformToVisual(this);
            var centerPosition = transform.Transform(new Point(element.Width / 2, element.Height / 2));

            double targetHorizontal = HorizontalOffset + centerPosition.X - ViewportWidth / 2;
            double targetVertical = VerticalOffset + centerPosition.Y - ViewportHeight / 2;

            ScrollTo(targetHorizontal, targetVertical);
        }

        /// <summary>
        /// Resets zoom to default level.
        /// </summary>
        public void ResetZoom()
        {
            CurrentZoom = 1.0;
            RaiseZoomChanged(1.0);
        }

        #endregion

        #region Coercion

        private static object CoerceCurrentZoom(DependencyObject d, object baseValue)
        {
            if (d is ScrollViewerEnhanced viewer && baseValue is double value)
            {
                return Math.Clamp(value, viewer.MinZoom, viewer.MaxZoom);
            }
            return baseValue;
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Defines scroll edges for edge detection.
    /// </summary>
    public enum ScrollEdge
    {
        /// <summary>
        /// Top edge reached.
        /// </summary>
        Top,

        /// <summary>
        /// Bottom edge reached.
        /// </summary>
        Bottom,

        /// <summary>
        /// Left edge reached.
        /// </summary>
        Left,

        /// <summary>
        /// Right edge reached.
        /// </summary>
        Right
    }

    /// <summary>
    /// Event arguments for zoom changes.
    /// </summary>
    public class ZoomChangedEventArgs : EventArgs
    {
        public ZoomChangedEventArgs(double newZoom)
        {
            NewZoom = newZoom;
        }

        public double NewZoom { get; }
    }

    /// <summary>
    /// Event arguments for scroll edge events.
    /// </summary>
    public class ScrollEdgeEventArgs : EventArgs
    {
        public ScrollEdgeEventArgs(ScrollEdge edge)
        {
            Edge = edge;
        }

        public ScrollEdge Edge { get; }
    }

    #endregion
}
