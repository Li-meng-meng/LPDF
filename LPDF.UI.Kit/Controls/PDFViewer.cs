using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32.SafeHandles;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// Main PDF viewer control for displaying PDF documents.
    /// Provides zooming, panning, and page navigation capabilities.
    /// </summary>
    public class PDFViewer : Control
    {
        static PDFViewer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PDFViewer),
                new FrameworkPropertyMetadata(typeof(PDFViewer)));
        }

        public PDFViewer()
        {
            this.Loaded += OnLoaded;
            this.Unloaded += OnUnloaded;
        }

        #region Dependency Properties

        /// <summary>
        /// Identifies the CurrentPage dependency property.
        /// </summary>
        public static readonly DependencyProperty CurrentPageProperty =
            DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(PDFViewer),
                new PropertyMetadata(1, OnCurrentPageChanged, CoerceCurrentPage));

        /// <summary>
        /// Gets or sets the current page number (1-based).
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
            DependencyProperty.Register(nameof(TotalPages), typeof(int), typeof(PDFViewer),
                new PropertyMetadata(0, OnTotalPagesChanged));

        /// <summary>
        /// Gets or sets the total number of pages in the document.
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
            DependencyProperty.Register(nameof(ZoomLevel), typeof(double), typeof(PDFViewer),
                new PropertyMetadata(1.0, OnZoomLevelChanged, CoerceZoomLevel));

        /// <summary>
        /// Gets or sets the zoom level (1.0 = 100%).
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
            DependencyProperty.Register(nameof(MinZoomLevel), typeof(double), typeof(PDFViewer),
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
            DependencyProperty.Register(nameof(MaxZoomLevel), typeof(double), typeof(PDFViewer),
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
        /// Identifies the IsToolbarVisible dependency property.
        /// </summary>
        public static readonly DependencyProperty IsToolbarVisibleProperty =
            DependencyProperty.Register(nameof(IsToolbarVisible), typeof(bool), typeof(PDFViewer),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether the toolbar is visible.
        /// </summary>
        public bool IsToolbarVisible
        {
            get => (bool)GetValue(IsToolbarVisibleProperty);
            set => SetValue(IsToolbarVisibleProperty, value);
        }

        /// <summary>
        /// Identifies the IsThumbnailVisible dependency property.
        /// </summary>
        public static readonly DependencyProperty IsThumbnailVisibleProperty =
            DependencyProperty.Register(nameof(IsThumbnailVisible), typeof(bool), typeof(PDFViewer),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether the thumbnail panel is visible.
        /// </summary>
        public bool IsThumbnailVisible
        {
            get => (bool)GetValue(IsThumbnailVisibleProperty);
            set => SetValue(IsThumbnailVisibleProperty, value);
        }

        /// <summary>
        /// Identifies the CanGoToPreviousPage dependency property.
        /// </summary>
        public static readonly DependencyProperty CanGoToPreviousPageProperty =
            DependencyProperty.Register(nameof(CanGoToPreviousPage), typeof(bool), typeof(PDFViewer),
                new PropertyMetadata(false));

        /// <summary>
        /// Gets whether navigation to the previous page is possible.
        /// </summary>
        public bool CanGoToPreviousPage
        {
            get => (bool)GetValue(CanGoToPreviousPageProperty);
            private set => SetValue(CanGoToPreviousPageProperty, value);
        }

        /// <summary>
        /// Identifies the CanGoToNextPage dependency property.
        /// </summary>
        public static readonly DependencyProperty CanGoToNextPageProperty =
            DependencyProperty.Register(nameof(CanGoToNextPage), typeof(bool), typeof(PDFViewer),
                new PropertyMetadata(false));

        /// <summary>
        /// Gets whether navigation to the next page is possible.
        /// </summary>
        public bool CanGoToNextPage
        {
            get => (bool)GetValue(CanGoToNextPageProperty);
            private set => SetValue(CanGoToNextPageProperty, value);
        }

        #endregion

        #region Commands

        /// <summary>
        /// Gets the command to navigate to the first page.
        /// </summary>
        public ICommand FirstPageCommand { get; }

        /// <summary>
        /// Gets the command to navigate to the previous page.
        /// </summary>
        public ICommand PreviousPageCommand { get; }

        /// <summary>
        /// Gets the command to navigate to the next page.
        /// </summary>
        public ICommand NextPageCommand { get; }

        /// <summary>
        /// Gets the command to navigate to the last page.
        /// </summary>
        public ICommand LastPageCommand { get; }

        /// <summary>
        /// Gets the command to zoom in.
        /// </summary>
        public ICommand ZoomInCommand { get; }

        /// <summary>
        /// Gets the command to zoom out.
        /// </summary>
        public ICommand ZoomOutCommand { get; }

        /// <summary>
        /// Gets the command to fit to width.
        /// </summary>
        public ICommand FitToWidthCommand { get; }

        /// <summary>
        /// Gets the command to fit to page.
        /// </summary>
        public ICommand FitToPageCommand { get; }

        #endregion

        #region Event Handlers

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateNavigationState();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            // Cleanup
        }

        private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PDFViewer viewer)
            {
                viewer.CoerceValue(CurrentPageProperty);
                viewer.UpdateNavigationState();
            }
        }

        private static void OnTotalPagesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PDFViewer viewer)
            {
                viewer.UpdateNavigationState();
            }
        }

        private static void OnZoomLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PDFViewer viewer)
            {
                viewer.CoerceValue(ZoomLevelProperty);
            }
        }

        #endregion

        #region Private Methods

        private void UpdateNavigationState()
        {
            CanGoToPreviousPage = CurrentPage > 1;
            CanGoToNextPage = CurrentPage < TotalPages;
        }

        #endregion

        #region Command Implementations

        private bool CanGoToFirstPage() => CurrentPage > 1;
        private void GoToFirstPage() => CurrentPage = 1;

        private bool CanExecuteGoToPreviousPage() => CurrentPage > 1;
        private void GoToPreviousPage() => CurrentPage = Math.Max(1, CurrentPage - 1);

        private bool CanExecuteGoToNextPage() => CurrentPage < TotalPages;
        private void GoToNextPage() => CurrentPage = Math.Min(TotalPages, CurrentPage + 1);

        private bool CanGoToLastPage() => CurrentPage < TotalPages;
        private void GoToLastPage() => CurrentPage = TotalPages;

        private bool CanZoomIn() => ZoomLevel < MaxZoomLevel;
        private void ZoomIn() => ZoomLevel = Math.Min(MaxZoomLevel, ZoomLevel + 0.25);

        private bool CanZoomOut() => ZoomLevel > MinZoomLevel;
        private void ZoomOut() => ZoomLevel = Math.Max(MinZoomLevel, ZoomLevel - 0.25);

        private void FitToWidth() => ZoomLevel = 1.0; // TODO: Calculate based on actual width
        private void FitToPage() => ZoomLevel = 1.0; // TODO: Calculate based on actual page size

        #endregion

        #region Coercion

        private static object CoerceCurrentPage(DependencyObject d, object baseValue)
        {
            if (d is PDFViewer viewer && baseValue is int value)
            {
                return Math.Clamp(value, 1, Math.Max(1, viewer.TotalPages));
            }
            return baseValue;
        }

        private static object CoerceZoomLevel(DependencyObject d, object baseValue)
        {
            if (d is PDFViewer viewer && baseValue is double value)
            {
                return Math.Clamp(value, viewer.MinZoomLevel, viewer.MaxZoomLevel);
            }
            return baseValue;
        }

        #endregion
    }
}
