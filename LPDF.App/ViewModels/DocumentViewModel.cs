using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using LPDF.App.Services;

namespace LPDF.App.ViewModels
{
    /// <summary>
    /// 文档ViewModel - 负责PDF文档的显示和交互逻辑
    /// </summary>
    public class DocumentViewModel : ViewModelBase
    {
        private readonly IDocumentService _documentService;
        private readonly IAnnotationService _annotationService;
        private readonly ISettingsService _settingsService;
        private readonly IResourceService _resourceService;

        private int _currentPageNumber = 1;
        private int _totalPages = 1;
        private double _zoomLevel = 1.0;
        private string _pageLayoutMode = "SinglePage";
        private bool _isLoading = false;
        private string _loadingMessage = "";

        public DocumentViewModel(
            IDocumentService documentService,
            IAnnotationService annotationService,
            ISettingsService settingsService,
            IResourceService resourceService)
        {
            _documentService = documentService ?? throw new ArgumentNullException(nameof(documentService));
            _annotationService = annotationService ?? throw new ArgumentNullException(nameof(annotationService));
            _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
            _resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));

            // 订阅服务事件
            _documentService.DocumentChanged += OnDocumentChanged;
            _annotationService.AnnotationChanged += OnAnnotationChanged;

            // 初始化命令
            InitializeCommands();

            // 加载显示设置
            LoadDisplaySettings();
        }

        #region 属性

        public int CurrentPageNumber
        {
            get => _currentPageNumber;
            set
            {
                if (SetProperty(ref _currentPageNumber, value))
                {
                    OnPropertyChanged(nameof(CurrentPageDisplay));
                    UpdatePageInfo();
                }
            }
        }

        public int TotalPages
        {
            get => _totalPages;
            private set
            {
                if (SetProperty(ref _totalPages, value))
                {
                    OnPropertyChanged(nameof(CurrentPageDisplay));
                    UpdatePageInfo();
                }
            }
        }

        public string CurrentPageDisplay => $"第 {CurrentPageNumber}/{TotalPages} 页";

        public double ZoomLevel
        {
            get => _zoomLevel;
            set
            {
                if (SetProperty(ref _zoomLevel, value))
                {
                    OnPropertyChanged(nameof(ZoomLevelDisplay));
                }
            }
        }

        public string ZoomLevelDisplay => $"{ZoomLevel:P0}";

        public string PageLayoutMode
        {
            get => _pageLayoutMode;
            set => SetProperty(ref _pageLayoutMode, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string LoadingMessage
        {
            get => _loadingMessage;
            set => SetProperty(ref _loadingMessage, value);
        }

        public bool HasDocument => _documentService.CurrentDocument != null;

        #endregion

        #region 集合属性

        public ObservableCollection<PageItem> Pages { get; } = new();
        public ObservableCollection<AnnotationItem> Annotations { get; } = new();

        #endregion

        #region 命令

        public ICommand FirstPageCommand { get; private set; } = null!;
        public ICommand PreviousPageCommand { get; private set; } = null!;
        public ICommand NextPageCommand { get; private set; } = null!;
        public ICommand LastPageCommand { get; private set; } = null!;
        public ICommand GoToPageCommand { get; private set; } = null!;

        public ICommand ZoomInCommand { get; private set; } = null!;
        public ICommand ZoomOutCommand { get; private set; } = null!;
        public ICommand ZoomToLevelCommand { get; private set; } = null!;
        public ICommand FitPageCommand { get; private set; } = null!;
        public ICommand FitWidthCommand { get; private set; } = null!;

        public ICommand RotateClockwiseCommand { get; private set; } = null!;
        public ICommand RotateCounterClockwiseCommand { get; private set; } = null!;

        public ICommand ToggleSinglePageCommand { get; private set; } = null!;
        public ICommand ToggleDoublePageCommand { get; private set; } = null!;
        public ICommand ToggleContinuousCommand { get; private set; } = null!;

        public ICommand AddTextAnnotationCommand { get; private set; } = null!;
        public ICommand AddHighlightAnnotationCommand { get; private set; } = null!;
        public ICommand AddShapeAnnotationCommand { get; private set; } = null!;
        public ICommand DeleteAnnotationCommand { get; private set; } = null!;

        #endregion

        #region 命令实现

        private void InitializeCommands()
        {
            FirstPageCommand = new RelayCommand(_ => GoToFirstPage(), _ => HasDocument && CurrentPageNumber > 1);
            PreviousPageCommand = new RelayCommand(_ => GoToPreviousPage(), _ => HasDocument && CurrentPageNumber > 1);
            NextPageCommand = new RelayCommand(_ => GoToNextPage(), _ => HasDocument && CurrentPageNumber < TotalPages);
            LastPageCommand = new RelayCommand(_ => GoToLastPage(), _ => HasDocument && CurrentPageNumber < TotalPages);
            GoToPageCommand = new RelayCommand<int>(GoToPage, page => HasDocument && page >= 1 && page <= TotalPages);

            ZoomInCommand = new RelayCommand(_ => ExecuteZoomIn(_), _ => HasDocument);
            ZoomOutCommand = new RelayCommand(_ => ExecuteZoomOut(_), _ => HasDocument);
            ZoomToLevelCommand = new RelayCommand<double>(ZoomToLevel, level => HasDocument && level > 0);
            FitPageCommand = new RelayCommand(_ => FitToPage(_), _ => HasDocument);
            FitWidthCommand = new RelayCommand(_ => FitToWidth(_), _ => HasDocument);

            RotateClockwiseCommand = new RelayCommand(_ => RotateClockwise(_), _ => HasDocument);
            RotateCounterClockwiseCommand = new RelayCommand(_ => RotateCounterClockwise(_), _ => HasDocument);

            ToggleSinglePageCommand = new RelayCommand(_ => SetPageLayout(_, "SinglePage"), _ => HasDocument);
            ToggleDoublePageCommand = new RelayCommand(_ => SetPageLayout(_, "DoublePage"), _ => HasDocument);
            ToggleContinuousCommand = new RelayCommand(_ => SetPageLayout(_, "Continuous"), _ => HasDocument);

            AddTextAnnotationCommand = new RelayCommand(_ => AddTextAnnotation(_), _ => HasDocument);
            AddHighlightAnnotationCommand = new RelayCommand(_ => AddHighlightAnnotation(_), _ => HasDocument);
            AddShapeAnnotationCommand = new RelayCommand(_ => AddShapeAnnotation(), _ => HasDocument);
            DeleteAnnotationCommand = new RelayCommand<AnnotationItem>(DeleteAnnotation, item => HasDocument && item != null);
        }

        #endregion

        #region 操作方法

        private void GoToFirstPage()
        {
            CurrentPageNumber = 1;
        }

        private void GoToPreviousPage()
        {
            if (CurrentPageNumber > 1)
                CurrentPageNumber--;
        }

        private void GoToNextPage()
        {
            if (CurrentPageNumber < TotalPages)
                CurrentPageNumber++;
        }

        private void GoToLastPage()
        {
            CurrentPageNumber = TotalPages;
        }

        private void GoToPage(int pageNumber)
        {
            if (pageNumber >= 1 && pageNumber <= TotalPages)
                CurrentPageNumber = pageNumber;
        }

        private void ExecuteZoomIn(object? _)
        {
            ZoomLevel = Math.Min(ZoomLevel + 0.25, 3.0);
        }

        private void ExecuteZoomOut(object? _)
        {
            ZoomLevel = Math.Max(ZoomLevel - 0.25, 0.25);
        }

        private void ZoomToLevel(double level)
        {
            ZoomLevel = Math.Clamp(level, 0.25, 3.0);
        }

        private void FitToPage(object? _)
        {
            ZoomLevel = 1.0;
            // TODO: 实现适应页面的具体逻辑
        }

        private void FitToWidth(object? _)
        {
            // TODO: 实现适应宽度的具体逻辑
        }

        private void RotateClockwise(object? _)
        {
            // TODO: 实现顺时针旋转逻辑
        }

        private void RotateCounterClockwise(object? _)
        {
            // TODO: 实现逆时针旋转逻辑
        }

        private void SetPageLayout(object? _, string layoutMode)
        {
            PageLayoutMode = layoutMode;
        }

        private void AddTextAnnotation(object? _)
        {
            // TODO: 实现添加文本注释的逻辑
        }

        private void AddHighlightAnnotation(object? _)
        {
            // TODO: 实现添加高亮注释的逻辑
        }

        private void AddShapeAnnotation()
        {
            // TODO: 实现添加图形注释的逻辑
        }

        private void DeleteAnnotation(AnnotationItem item)
        {
            // TODO: 实现删除注释的逻辑
        }

        #endregion

        #region 事件处理

        private void OnDocumentChanged(object? sender, DocumentChangedEventArgs e)
        {
            if (e.NewDocument != null)
            {
                LoadDocumentPages();
                LoadDocumentAnnotations();
            }
            else
            {
                ClearDocumentData();
            }

            OnPropertyChanged(nameof(HasDocument));
        }

        private void OnAnnotationChanged(object? sender, AnnotationChangedEventArgs e)
        {
            LoadDocumentAnnotations();
        }

        #endregion

        #region 辅助方法

        private void LoadDisplaySettings()
        {
            var displaySettings = _settingsService.DisplaySettings;
            ZoomLevel = displaySettings.DefaultZoom;
            PageLayoutMode = displaySettings.PageLayout;
        }

        private void LoadDocumentPages()
        {
            Pages.Clear();

            // TODO: 实现从实际文档加载页面信息
            // 这里暂时使用模拟数据
            TotalPages = 10;
            for (int i = 1; i <= TotalPages; i++)
            {
                Pages.Add(new PageItem
                {
                    PageNumber = i,
                    Width = 595,  // A4 宽度（点）
                    Height = 842  // A4 高度（点）
                });
            }

            CurrentPageNumber = 1;
        }

        private void LoadDocumentAnnotations()
        {
            Annotations.Clear();

            // TODO: 实现从实际文档加载注释信息
            // 这里暂时使用模拟数据
            if (HasDocument)
            {
                Annotations.Add(new AnnotationItem
                {
                    Id = "1",
                    PageNumber = 1,
                    Type = "Text",
                    Author = "用户",
                    Contents = "这是一个测试注释",
                    CreatedDate = DateTime.Now
                });
            }
        }

        private void ClearDocumentData()
        {
            Pages.Clear();
            Annotations.Clear();
            CurrentPageNumber = 1;
            TotalPages = 1;
            ZoomLevel = 1.0;
        }

        private void UpdatePageInfo()
        {
            // 更新页面信息显示
            OnPropertyChanged(nameof(CurrentPageDisplay));
        }

        #endregion

        #region 数据模型

        public class PageItem
        {
            public int PageNumber { get; set; }
            public double Width { get; set; }
            public double Height { get; set; }
            public double Rotation { get; set; }
        }

        public class AnnotationItem
        {
            public string Id { get; set; } = string.Empty;
            public int PageNumber { get; set; }
            public string Type { get; set; } = string.Empty;
            public string Author { get; set; } = string.Empty;
            public string Contents { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; }
            public DateTime ModifiedDate { get; set; }
            public string Color { get; set; } = "#FF0000";
        }

        #endregion
    }
}