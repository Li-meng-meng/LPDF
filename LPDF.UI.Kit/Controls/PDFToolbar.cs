using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// Toolbar control for PDF viewer with navigation, zoom, and view mode controls.
    /// </summary>
    public class PDFToolbar : Control
    {
        static PDFToolbar()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PDFToolbar),
                new FrameworkPropertyMetadata(typeof(PDFToolbar)));
        }

        public PDFToolbar()
        {
            this.Loaded += OnLoaded;
        }

        #region Dependency Properties

        /// <summary>
        /// Identifies the CurrentPage dependency property.
        /// </summary>
        public static readonly DependencyProperty CurrentPageProperty =
            DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(PDFToolbar),
                new PropertyMetadata(1));

        /// <summary>
        /// Gets or sets the current page number.
        /// </summary>
        public int CurrentPage
        {
            get => (int)GetValue(CurrentPageProperty);
            set => SetValue(CurrentPageProperty, value);
        }

        /// <summary>
        /// Identifies the TotalPages dependency property.
        /// </summary>
        public static readonly DependencyProperty TotalPagesProperty =
            DependencyProperty.Register(nameof(TotalPages), typeof(int), typeof(PDFToolbar),
                new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the total number of pages.
        /// </summary>
        public int TotalPages
        {
            get => (int)GetValue(TotalPagesProperty);
            set => SetValue(TotalPagesProperty, value);
        }

        /// <summary>
        /// Identifies the ZoomLevel dependency property.
        /// </summary>
        public static readonly DependencyProperty ZoomLevelProperty =
            DependencyProperty.Register(nameof(ZoomLevel), typeof(double), typeof(PDFToolbar),
                new PropertyMetadata(1.0));

        /// <summary>
        /// Gets or sets the zoom level.
        /// </summary>
        public double ZoomLevel
        {
            get => (double)GetValue(ZoomLevelProperty);
            set => SetValue(ZoomLevelProperty, value);
        }

        /// <summary>
        /// Identifies the ViewMode dependency property.
        /// </summary>
        public static readonly DependencyProperty ViewModeProperty =
            DependencyProperty.Register(nameof(ViewMode), typeof(PDFViewMode), typeof(PDFToolbar),
                new PropertyMetadata(PDFViewMode.SinglePage));

        /// <summary>
        /// Gets or sets the current view mode.
        /// </summary>
        public PDFViewMode ViewMode
        {
            get => (PDFViewMode)GetValue(ViewModeProperty);
            set => SetValue(ViewModeProperty, value);
        }

        /// <summary>
        /// Identifies the IsSearchEnabled dependency property.
        /// </summary>
        public static readonly DependencyProperty IsSearchEnabledProperty =
            DependencyProperty.Register(nameof(IsSearchEnabled), typeof(bool), typeof(PDFToolbar),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether search functionality is enabled.
        /// </summary>
        public bool IsSearchEnabled
        {
            get => (bool)GetValue(IsSearchEnabledProperty);
            set => SetValue(IsSearchEnabledProperty, value);
        }

        /// <summary>
        /// Identifies the IsPrintEnabled dependency property.
        /// </summary>
        public static readonly DependencyProperty IsPrintEnabledProperty =
            DependencyProperty.Register(nameof(IsPrintEnabled), typeof(bool), typeof(PDFToolbar),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether print functionality is enabled.
        /// </summary>
        public bool IsPrintEnabled
        {
            get => (bool)GetValue(IsPrintEnabledProperty);
            set => SetValue(IsPrintEnabledProperty, value);
        }

        /// <summary>
        /// Identifies the ShowPageNumbers dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowPageNumbersProperty =
            DependencyProperty.Register(nameof(ShowPageNumbers), typeof(bool), typeof(PDFToolbar),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether page number controls are shown.
        /// </summary>
        public bool ShowPageNumbers
        {
            get => (bool)GetValue(ShowPageNumbersProperty);
            set => SetValue(ShowPageNumbersProperty, value);
        }

        #endregion

        #region Commands

        /// <summary>
        /// Gets or sets the command for opening files.
        /// </summary>
        public ICommand OpenCommand { get; set; }

        /// <summary>
        /// Gets or sets the command for printing.
        /// </summary>
        public ICommand PrintCommand { get; set; }

        /// <summary>
        /// Gets or sets the command for searching.
        /// </summary>
        public ICommand SearchCommand { get; set; }

        #endregion

        #region Events

        /// <summary>
        /// Event raised when the view mode changes.
        /// </summary>
        public event EventHandler<ViewModeChangedEventArgs> ViewModeChanged;

        /// <summary>
        /// Event raised when a page number is entered.
        /// </summary>
        public event EventHandler<PageNavigateEventArgs> PageNavigateRequested;

        #endregion

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Initialize toolbar state
        }

        #region Internal Methods

        internal void RaiseViewModeChanged(PDFViewMode newMode)
        {
            ViewModeChanged?.Invoke(this, new ViewModeChangedEventArgs(newMode));
        }

        internal void RaisePageNavigateRequested(int pageNumber)
        {
            PageNavigateRequested?.Invoke(this, new PageNavigateEventArgs(pageNumber));
        }

        #endregion
    }

    #region Enums

    /// <summary>
    /// Defines the viewing modes for PDF documents.
    /// </summary>
    public enum PDFViewMode
    {
        /// <summary>
        /// Display one page at a time.
        /// </summary>
        SinglePage,

        /// <summary>
        /// Display two pages side by side.
        /// </summary>
        TwoPages,

        /// <summary>
        /// Display pages in a continuous vertical scroll.
        /// </summary>
        Continuous,

        /// <summary>
        /// Display two pages side by side in continuous vertical scroll.
        /// </summary>
        TwoPageContinuous,

        /// <summary>
        /// Display pages in a horizontal scroll.
        /// </summary>
        Horizontal,

        /// <summary>
        /// Display pages as thumbnails only.
        /// </summary>
        Thumbnail
    }

    #endregion

    #region Event Args

    /// <summary>
    /// Event arguments for view mode changes.
    /// </summary>
    public class ViewModeChangedEventArgs : EventArgs
    {
        public ViewModeChangedEventArgs(PDFViewMode newMode)
        {
            NewMode = newMode;
        }

        public PDFViewMode NewMode { get; }
    }

    /// <summary>
    /// Event arguments for page navigation requests.
    /// </summary>
    public class PageNavigateEventArgs : EventArgs
    {
        public PageNavigateEventArgs(int pageNumber)
        {
            PageNumber = pageNumber;
        }

        public int PageNumber { get; }
    }

    #endregion
}
