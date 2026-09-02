using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LPDF.UI.Kit.Controls
{
    /// <summary>
    /// Page navigation control with first/previous/next/last buttons and page selector.
    /// </summary>
    public class PageNavigation : Control
    {
        static PageNavigation()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PageNavigation),
                new FrameworkPropertyMetadata(typeof(PageNavigation)));
        }

        public PageNavigation()
        {
            this.Loaded += OnLoaded;
        }

        #region Dependency Properties

        /// <summary>
        /// Identifies the CurrentPage dependency property.
        /// </summary>
        public static readonly DependencyProperty CurrentPageProperty =
            DependencyProperty.Register(nameof(CurrentPage), typeof(int), typeof(PageNavigation),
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
            DependencyProperty.Register(nameof(TotalPages), typeof(int), typeof(PageNavigation),
                new PropertyMetadata(0, OnTotalPagesChanged));

        /// <summary>
        /// Gets or sets the total number of pages.
        /// </summary>
        public int TotalPages
        {
            get => (int)GetValue(TotalPagesProperty);
            set => SetValue(TotalPagesProperty, value);
        }

        /// <summary>
        /// Identifies the ShowPageNumber dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowPageNumberProperty =
            DependencyProperty.Register(nameof(ShowPageNumber), typeof(bool), typeof(PageNavigation),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether the page number input is shown.
        /// </summary>
        public bool ShowPageNumber
        {
            get => (bool)GetValue(ShowPageNumberProperty);
            set => SetValue(ShowPageNumberProperty, value);
        }

        /// <summary>
        /// Identifies the ShowPageCount dependency property.
        /// </summary>
        public static readonly DependencyProperty ShowPageCountProperty =
            DependencyProperty.Register(nameof(ShowPageCount), typeof(bool), typeof(PageNavigation),
                new PropertyMetadata(true));

        /// <summary>
        /// Gets or sets whether the page count is shown.
        /// </summary>
        public bool ShowPageCount
        {
            get => (bool)GetValue(ShowPageCountProperty);
            set => SetValue(ShowPageCountProperty, value);
        }

        /// <summary>
        /// Identifies the NavigationStyle dependency property.
        /// </summary>
        public static readonly DependencyProperty NavigationStyleProperty =
            DependencyProperty.Register(nameof(NavigationStyle), typeof(NavigationButtonStyle), typeof(PageNavigation),
                new PropertyMetadata(NavigationButtonStyle.Arrows));

        /// <summary>
        /// Gets or sets the navigation button style.
        /// </summary>
        public NavigationButtonStyle NavigationStyle
        {
            get => (NavigationButtonStyle)GetValue(NavigationStyleProperty);
            set => SetValue(NavigationStyleProperty, value);
        }

        /// <summary>
        /// Identifies the CanGoToPreviousPage dependency property.
        /// </summary>
        public static readonly DependencyProperty CanGoToPreviousPageProperty =
            DependencyProperty.Register(nameof(CanGoToPreviousPage), typeof(bool), typeof(PageNavigation),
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
            DependencyProperty.Register(nameof(CanGoToNextPage), typeof(bool), typeof(PageNavigation),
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
        /// Gets the command to navigate to a specific page.
        /// </summary>
        public ICommand GoToPageCommand { get; }

        #endregion

        #region Events

        /// <summary>
        /// Event raised when the current page changes.
        /// </summary>
        public event EventHandler<PageChangedEventArgs> PageChanged;

        /// <summary>
        /// Event raised when page navigation is requested.
        /// </summary>
        public event EventHandler<PageNavigationRequestedEventArgs> PageNavigationRequested;

        #endregion

        #region Event Handlers

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateNavigationState();
        }

        private static void OnCurrentPageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PageNavigation nav)
            {
                nav.CoerceValue(CurrentPageProperty);
                nav.UpdateNavigationState();
                nav.OnPageChanged();
            }
        }

        private static void OnTotalPagesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PageNavigation nav)
            {
                nav.UpdateNavigationState();
            }
        }

        #endregion

        #region Protected Methods

        /// <summary>
        /// Raises the PageChanged event.
        /// </summary>
        protected virtual void OnPageChanged()
        {
            PageChanged?.Invoke(this, new PageChangedEventArgs(CurrentPage));
        }

        /// <summary>
        /// Raises the PageNavigationRequested event.
        /// </summary>
        protected virtual void OnPageNavigationRequested(int targetPage)
        {
            PageNavigationRequested?.Invoke(this, new PageNavigationRequestedEventArgs(targetPage));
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

        private bool CanGoToPage(int pageNumber) => pageNumber >= 1 && pageNumber <= TotalPages;
        private void GoToPage(int pageNumber)
        {
            if (pageNumber >= 1 && pageNumber <= TotalPages)
            {
                CurrentPage = pageNumber;
            }
        }

        #endregion

        #region Coercion

        private static object CoerceCurrentPage(DependencyObject d, object baseValue)
        {
            if (d is PageNavigation nav && baseValue is int value)
            {
                return Math.Clamp(value, 1, Math.Max(1, nav.TotalPages));
            }
            return baseValue;
        }

        #endregion
    }

    #region Supporting Classes

    /// <summary>
    /// Defines the visual style for navigation buttons.
    /// </summary>
    public enum NavigationButtonStyle
    {
        /// <summary>
        /// Uses arrow symbols (◀ ▶).
        /// </summary>
        Arrows,

        /// <summary>
        /// Uses text labels (Previous Next).
        /// </summary>
        Text,

        /// <summary>
        /// Uses page numbers (1 2 3...).
        /// </summary>
        Numbers,

        /// <summary>
        /// Uses icons (⏮ ◀ ▶ ⏭).
        /// </summary>
        Icons
    }

    /// <summary>
    /// Event arguments for page changes.
    /// </summary>
    public class PageChangedEventArgs : EventArgs
    {
        public PageChangedEventArgs(int newPage)
        {
            NewPage = newPage;
        }

        public int NewPage { get; }
    }

    /// <summary>
    /// Event arguments for page navigation requests.
    /// </summary>
    public class PageNavigationRequestedEventArgs : EventArgs
    {
        public PageNavigationRequestedEventArgs(int targetPage)
        {
            TargetPage = targetPage;
        }

        public int TargetPage { get; }
    }

    #endregion
}
