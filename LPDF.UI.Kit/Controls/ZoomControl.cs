using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// Zoom control with slider, buttons, and preset zoom levels for document viewing.
    /// </summary>
    public class ZoomControl : Control
    {
        static ZoomControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ZoomControl),
                new FrameworkPropertyMetadata(typeof(ZoomControl)));
        }

        public ZoomControl()
        {
            this.Loaded += OnLoaded;
            this.Unloaded += OnUnloaded;
        }

        #region Dependency Properties

        /// <summary>
        /// Identifies the ZoomLevel dependency property.
        /// </summary>
        public static readonly DependencyProperty ZoomLevelProperty =
            DependencyProperty.Register(nameof(ZoomLevel), typeof(double), typeof(ZoomControl),
                new PropertyMetadata(1.0, OnZoomLevelChanged, CoerceZoomLevel));

        /// <summary>
        /// Gets or sets the current zoom level (1.0 = 100%).
        /// </summary>
        public double ZoomLevel
        {
            get => (double)GetValue(ZoomLevelProperty);
            set => SetValue(ZoomLevelProperty, value);
        }

        /// <summary>
        /// Identifies the MinZoomLevel dependency property.
        /// </summary>
        public static readonly DependencyProperty MinZoomLevelProperty =
            DependencyProperty.Register(nameof(MinZoomLevel), typeof(double), typeof(ZoomControl),
                new PropertyMetadata(0.1));

        /// <summary>
        /// Gets or sets the minimum zoom level.
        /// </summary>
        public double MinZoomLevel
        {
            get => (double)GetValue(MinZoomLevelProperty);
            set => SetValue(MinZoomLevelProperty, value);
        }

        /// <summary>
        /// Identifies the MaxZoomLevel dependency property.
        /// </summary>
        public static readonly DependencyProperty MaxZoomLevelProperty =
            DependencyProperty.Register(nameof(MaxZoomLevel), typeof(double), typeof(ZoomControl),
                new PropertyMetadata(5.0));

        /// <summary>
        /// Gets or sets the maximum zoom level.
        /// </summary>
        public double MaxZoomLevel
        {
            get => (double)GetValue(MaxZoomLevelProperty);
            set => SetValue(MaxZoomLevelProperty, value);
        }

        /// <summary>
        /// Identifies the ZoomIncrement dependency property.
        /// </summary>
        public static readonly DependencyProperty ZoomIncrementProperty =
            DependencyProperty.Register(nameof(ZoomIncrement), typeof(double), typeof(ZoomControl),
                new PropertyMetadata(0.25));

        /// <summary>
        /// Gets or sets the zoom increment/decrement amount.
        /// </summary>
        public double ZoomIncrement
        {
            get => (double)GetValue(ZoomIncrementProperty);
            set => SetValue(ZoomIncrementProperty, value);
        }

        /// <summary>
        /// Identifies the ShowSlider dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowSliderProperty =
            DependencyProperty.Register(nameof(ShowSlider), typeof(bool), typeof(ZoomControl),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether the zoom slider is shown.
        /// </summary>
        public bool ShowSlider
        {
            get => (bool)GetValue(ShowSliderProperty);
            set => SetValue(ShowSliderProperty, value);
        }

        /// <summary>
        /// Identifies the ShowPresets dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowPresetsProperty =
            DependencyProperty.Register(nameof(ShowPresets), typeof(bool), typeof(ZoomControl),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether preset zoom buttons are shown.
        /// </summary>
        public bool ShowPresets
        {
            get => (bool)GetValue(ShowPresetsProperty);
            set => SetValue(ShowPresetsProperty, value);
        }

        /// <summary>
        /// Identifies the PresetZoomLevels dependency property.
        /// </summary>
        public static readonly DependencyProperty PresetZoomLevelsProperty =
            DependencyProperty.Register(nameof(PresetZoomLevels), typeof(double[]), typeof(ZoomControl),
                new PropertyMetadata(new double[] { 0.25, 0.5, 0.75, 1.0, 1.25, 1.5, 2.0, 3.0, 4.0 }));

        /// <summary>
        /// Gets or sets the available preset zoom levels.
        /// </summary>
        public double[] PresetZoomLevels
        {
            get => (double[])GetValue(PresetZoomLevelsProperty);
            set => SetValue(PresetZoomLevelsProperty, value);
        }

        #endregion

        #region Commands

        /// <summary>
        /// Gets the command to zoom in.
        /// </summary>
        public ICommand ZoomInCommand { get; }

        /// <summary>
        /// Gets the command to zoom out.
        /// </summary>
        public ICommand ZoomOutCommand { get; }

        /// <summary>
        /// Gets the command to set a specific zoom level.
        /// </summary>
        public ICommand SetZoomCommand { get; }

        /// <summary>
        /// Gets the command to fit to width.
        /// </summary>
        public ICommand FitToWidthCommand { get; }

        /// <summary>
        /// Gets the command to fit to page.
        /// </summary>
        public ICommand FitToPageCommand { get; }

        #endregion

        #region Events

        /// <summary>
        /// Event raised when the zoom level changes.
        /// </summary>
        public event EventHandler<ZoomLevelChangedEventArgs> ZoomLevelChanged;

        #endregion

        #region Private Fields

        private DispatcherTimer _zoomChangedTimer;

        #endregion

        #region Event Handlers

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Initialize zoom change timer for debouncing
            _zoomChangedTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(150)
            };
            _zoomChangedTimer.Tick += OnZoomChangedTimerTick;
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            _zoomChangedTimer?.Stop();
        }

        private static void OnZoomLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ZoomControl control)
            {
                control.CoerceValue(ZoomLevelProperty);
                control.OnZoomLevelChanged();
            }
        }

        private void OnZoomChangedTimerTick(object sender, EventArgs e)
        {
            _zoomChangedTimer.Stop();
            RaiseZoomLevelChanged();
        }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Raises the ZoomLevelChanged event.
        /// </summary>
        protected virtual void RaiseZoomLevelChanged()
        {
            ZoomLevelChanged?.Invoke(this, new ZoomLevelChangedEventArgs(ZoomLevel));
        }

        /// <summary>
        /// Called when the zoom level changes.
        /// </summary>
        protected virtual void OnZoomLevelChanged()
        {
            // Debounce rapid changes
            _zoomChangedTimer?.Stop();
            _zoomChangedTimer?.Start();
        }

        #endregion

        #region Command Implementations

        private bool CanZoomIn() => ZoomLevel < MaxZoomLevel;
        private void ZoomIn() => ZoomLevel = Math.Min(MaxZoomLevel, ZoomLevel + ZoomIncrement);

        private bool CanZoomOut() => ZoomLevel > MinZoomLevel;
        private void ZoomOut() => ZoomLevel = Math.Max(MinZoomLevel, ZoomLevel - ZoomIncrement);

        private bool CanSetZoom(double level) => level >= MinZoomLevel && level <= MaxZoomLevel;
        private void SetZoom(double level) => ZoomLevel = Math.Clamp(level, MinZoomLevel, MaxZoomLevel);

        private void FitToWidth()
        {
            // TODO: Implement fit to width logic based on container
            ZoomLevel = 1.0;
            RaiseZoomLevelChanged();
        }

        private void FitToPage()
        {
            // TODO: Implement fit to page logic based on container
            ZoomLevel = 1.0;
            RaiseZoomLevelChanged();
        }

        #endregion

        #region Coercion

        private static object CoerceZoomLevel(DependencyObject d, object baseValue)
        {
            if (d is ZoomControl control && baseValue is double value)
            {
                return Math.Clamp(value, control.MinZoomLevel, control.MaxZoomLevel);
            }
            return baseValue;
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Event arguments for zoom level changes.
    /// </summary>
    public class ZoomLevelChangedEventArgs : EventArgs
    {
        public ZoomLevelChangedEventArgs(double newLevel)
        {
            NewLevel = newLevel;
        }

        public double NewLevel { get; }
    }

    #endregion
}
