using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// Thumbnail view control for displaying PDF page thumbnails with navigation support.
    /// </summary>
    public class PDFThumbnailView : Control
    {
        static PDFThumbnailView()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PDFThumbnailView),
                new FrameworkPropertyMetadata(typeof(PDFThumbnailView)));
        }

        public PDFThumbnailView()
        {
            this.Loaded += OnLoaded;
            Thumbnails = new ObservableCollection<PageThumbnail>();
        }

        #region Dependency Properties

        /// <summary>
        /// Identifies the CurrentPage dependency property.
        /// </summary>
        public static readonly DependencyProperty CurrentPageProperty =
            DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(PDFThumbnailView),
                new PropertyMetadata(1, OnCurrentPageChanged));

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
            DependencyProperty.Register(nameof(TotalPages), typeof(int), typeof(PDFThumbnailView),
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
        /// Identifies the ThumbnailSize dependency property.
        /// </summary>
        public static readonly DependencyProperty ThumbnailSizeProperty =
            DependencyProperty.Register(nameof(ThumbnailSize), typeof(double), typeof(PDFThumbnailView),
                new PropertyMetadata(120.0, OnThumbnailSizeChanged));

        /// <summary>
        /// Gets or sets the size of thumbnails in pixels.
        /// </summary>
        public double ThumbnailSize
        {
            get => (double)GetValue(ThumbnailSizeProperty);
            set => SetValue(ThumbnailSizeProperty, value);
        }

        /// <summary>
        /// Identifies the ShowPageNumbers dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowPageNumbersProperty =
            DependencyProperty.Register(nameof(ShowPageNumbers), typeof(bool), typeof(PDFThumbnailView),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether page numbers are shown on thumbnails.
        /// </summary>
        public bool ShowPageNumbers
        {
            get => (bool)GetValue(ShowPageNumbersProperty);
            set => SetValue(ShowPageNumbersProperty, value);
        }

        /// <summary>
        /// Identifies the SelectedBrush dependency property.
        /// </summary>
        public static readonly DependencyProperty SelectedBrushProperty =
            DependencyProperty.Register(nameof(SelectedBrush), typeof(Brush), typeof(PDFThumbnailView),
                new PropertyMetadata(Brushes.LightBlue));

        /// <summary>
        /// Gets or sets the brush used for the selected thumbnail.
        /// </summary>
        public Brush SelectedBrush
        {
            get => (Brush)GetValue(SelectedBrushProperty);
            set => SetValue(SelectedBrushProperty, value);
        }

        /// <summary>
        /// Identifies the HoverBrush dependency property.
        /// </summary>
        public static readonly DependencyProperty HoverBrushProperty =
            DependencyProperty.Register(nameof(HoverBrush), typeof(Brush), typeof(PDFThumbnailView),
                new PropertyMetadata(Brushes.LightGray));

        /// <summary>
        /// Gets or sets the brush used for hover state.
        /// </summary>
        public Brush HoverBrush
        {
            get => (Brush)GetValue(HoverBrushProperty);
            set => SetValue(HoverBrushProperty, value);
        }

        /// <summary>
        /// Identifies the ThumbnailSpacing dependency property.
        /// </summary>
        public static readonly DependencyProperty ThumbnailSpacingProperty =
            DependencyProperty.Register(nameof(ThumbnailSpacing), typeof(double), typeof(PDFThumbnailView),
                new PropertyMetadata(8.0));

        /// <summary>
        /// Gets or sets the spacing between thumbnails.
        /// </summary>
        public double ThumbnailSpacing
        {
            get => (double)GetValue(ThumbnailSpacingProperty);
            set => SetValue(ThumbnailSpacingProperty, value);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the collection of page thumbnails.
        /// </summary>
        public ObservableCollection<PageThumbnail> Thumbnails { get; }

        #endregion

        #region Commands

        /// <summary>
        /// Gets or sets the command executed when a thumbnail is clicked.
        /// </summary>
        public ICommand ThumbnailClickCommand { get; set; }

        #endregion

        #region Events

        /// <summary>
        /// Event raised when a page is selected via thumbnail.
        /// </summary>
        public event EventHandler<PageSelectedEventArgs> PageSelected;

        #endregion

        #region Event Handlers

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // Initialize thumbnail view
            UpdateThumbnails();
        }

        private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PDFThumbnailView view)
            {
                view.UpdateThumbnailSelection();
            }
        }

        private static void OnTotalPagesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PDFThumbnailView view)
            {
                view.UpdateThumbnails();
            }
        }

        private static void OnThumbnailSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PDFThumbnailView view)
            {
                view.UpdateThumbnailSizes();
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Scrolls to make the specified page visible in the thumbnail view.
        /// </summary>
        public void ScrollToPage(int pageNumber)
        {
            if (pageNumber >= 1 && pageNumber <= TotalPages)
            {
                // Implementation will be in the template
                // This raises an event that the template can listen to
                RaiseScrollToPageRequested(pageNumber);
            }
        }

        /// <summary>
        /// Refreshes all thumbnails.
        /// </summary>
        public void RefreshThumbnails()
        {
            UpdateThumbnails();
        }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Raises the PageSelected event.
        /// </summary>
        protected virtual void OnPageSelected(int pageNumber)
        {
            PageSelected?.Invoke(this, new PageSelectedEventArgs(pageNumber));
        }

        /// <summary>
        /// Raises the ScrollToPageRequested event.
        /// </summary>
        protected virtual void RaiseScrollToPageRequested(int pageNumber)
        {
            // This will be handled by the template via an event
            // or can be exposed as a routed event
        }

        #endregion

        #region Private Methods

        private void UpdateThumbnails()
        {
            Thumbnails.Clear();

            for (int i = 1; i <= TotalPages; i++)
            {
                Thumbnails.Add(new PageThumbnail
                {
                    PageNumber = i,
                    IsSelected = i == CurrentPage,
                    Width = ThumbnailSize,
                    Height = ThumbnailSize * 1.414 // A4 aspect ratio approximately
                });
            }
        }

        private void UpdateThumbnailSelection()
        {
            foreach (var thumbnail in Thumbnails)
            {
                thumbnail.IsSelected = thumbnail.PageNumber == CurrentPage;
            }
        }

        private void UpdateThumbnailSizes()
        {
            foreach (var thumbnail in Thumbnails)
            {
                thumbnail.Width = ThumbnailSize;
                thumbnail.Height = ThumbnailSize * 1.414;
            }
        }

        #endregion

        #region Internal Methods

        internal void OnThumbnailClicked(int pageNumber)
        {
            CurrentPage = pageNumber;
            OnPageSelected(pageNumber);
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Represents a single page thumbnail in the thumbnail view.
    /// </summary>
    public class PageThumbnail : DependencyObject
    {
        /// <summary>
        /// Identifies the PageNumber dependency property.
        /// </summary>
        public static readonly DependencyProperty PageNumberProperty =
            DependencyProperty.Register(nameof(PageNumber), typeof(int), typeof(PageThumbnail),
                new PropertyMetadata(0));

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        public int PageNumber
        {
            get => (int)GetValue(PageNumberProperty);
            set => SetValue(PageNumberProperty, value);
        }

        /// <summary>
        /// Identifies the IsSelected dependency property.
        /// </summary>
        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register(nameof(IsSelected), typeof(bool), typeof(PageThumbnail),
                new PropertyMetadata(false));

        /// <summary>
        /// Gets or sets whether this thumbnail is selected.
        /// </summary>
        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        /// <summary>
        /// Identifies the Width dependency property.
        /// </summary>
        public static readonly DependencyProperty WidthProperty =
            DependencyProperty.Register(nameof(Width), typeof(double), typeof(PageThumbnail),
                new PropertyMetadata(120.0));

        /// <summary>
        /// Gets or sets the width of the thumbnail.
        /// </summary>
        public double Width
        {
            get => (double)GetValue(WidthProperty);
            set => SetValue(WidthProperty, value);
        }

        /// <summary>
        /// Identifies the Height dependency property.
        /// </summary>
        public static readonly DependencyProperty HeightProperty =
            DependencyProperty.Register(nameof(Height), typeof(double), typeof(PageThumbnail),
                new PropertyMetadata(169.68));

        /// <summary>
        /// Gets or sets the height of the thumbnail.
        /// </summary>
        public double Height
        {
            get => (double)GetValue(HeightProperty);
            set => SetValue(HeightProperty, value);
        }

        /// <summary>
        /// Identifies the ThumbnailImage dependency property.
        /// </summary>
        public static readonly DependencyProperty ThumbnailImageProperty =
            DependencyProperty.Register(nameof(ThumbnailImage), typeof(ImageSource), typeof(PageThumbnail),
                new PropertyMetadata(null));

        /// <summary>
        /// Gets or sets the image source for the thumbnail.
        /// </summary>
        public ImageSource ThumbnailImage
        {
            get => (ImageSource)GetValue(ThumbnailImageProperty);
            set => SetValue(ThumbnailImageProperty, value);
        }
    }

    /// <summary>
    /// Event arguments for page selection events.
    /// </summary>
    public class PageSelectedEventArgs : EventArgs
    {
        public PageSelectedEventArgs(int pageNumber)
        {
            PageNumber = pageNumber;
        }

        public int PageNumber { get; }
    }

    #endregion
}
