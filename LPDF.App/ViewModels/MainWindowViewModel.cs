using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using LPDF.App.Services;

namespace LPDF.App.ViewModels
{
    /// <summary>
    /// 主窗口ViewModel - 实现MVVM模式，包含主窗口的所有业务逻辑
    /// </summary>
    public class MainWindowViewModel : ViewModelBase, IDisposable
    {
        private readonly IDocumentService _documentService;
        private readonly IAnnotationService _annotationService;
        private readonly ISettingsService _settingsService;
        private readonly IResourceService _resourceService;

        private string _title = "LPDF 阅读器";
        private bool _isFileOpen;
        private string _statusMessage = "就绪";
        private string _pageInfo = "第 1/1 页";
        private double _zoomLevel = 1.0;
        private bool _showToolbar = true;
        private bool _showSidebar = true;
        private bool _showStatusBar = true;
        private bool _canUndo;
        private bool _canRedo;
        private object? _pdfViewerContent;

        public MainWindowViewModel(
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
            _resourceService.LanguageChanged += OnLanguageChanged;

            // 初始化命令
            InitializeCommands();

            // 加载设置
            LoadSettings();
        }

        #region 属性

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public bool IsFileOpen
        {
            get => _isFileOpen;
            set => SetProperty(ref _isFileOpen, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public string PageInfo
        {
            get => _pageInfo;
            set => SetProperty(ref _pageInfo, value);
        }

        public double ZoomLevel
        {
            get => _zoomLevel;
            set
            {
                if (SetProperty(ref _zoomLevel, value))
                {
                    OnPropertyChanged(nameof(ZoomLevelText));
                }
            }
        }

        public string ZoomLevelText => $"缩放: {ZoomLevel:P0}";

        public bool ShowToolbar
        {
            get => _showToolbar;
            set => SetProperty(ref _showToolbar, value);
        }

        public bool ShowSidebar
        {
            get => _showSidebar;
            set => SetProperty(ref _showSidebar, value);
        }

        public bool ShowStatusBar
        {
            get => _showStatusBar;
            set => SetProperty(ref _showStatusBar, value);
        }

        public bool CanUndo
        {
            get => _canUndo;
            set => SetProperty(ref _canUndo, value);
        }

        public bool CanRedo
        {
            get => _canRedo;
            set => SetProperty(ref _canRedo, value);
        }

        public object? PdfViewerContent
        {
            get => _pdfViewerContent;
            set => SetProperty(ref _pdfViewerContent, value);
        }

        #endregion

        #region 本地化属性

        public string FileMenuHeader => _resourceService.GetString("File_Open")?.Split('/')[0] ?? "文件";
        public string EditMenuHeader => "编辑";
        public string ViewMenuHeader => "视图";
        public string ToolsMenuHeader => "工具";
        public string HelpMenuHeader => "帮助";

        public string OpenFileCommandText => _resourceService.GetString("File_Open") ?? "打开文件";
        public string CloseFileCommandText => _resourceService.GetString("File_Close") ?? "关闭文件";
        public string SaveCommandText => _resourceService.GetString("File_Save") ?? "保存";
        public string SaveAsCommandText => _resourceService.GetString("File_SaveAs") ?? "另存为";
        public string ExitCommandText => "退出";

        public string UndoCommandText => _resourceService.GetString("Edit_Undo") ?? "撤销";
        public string RedoCommandText => _resourceService.GetString("Edit_Redo") ?? "重做";
        public string SelectAllCommandText => "全选";

        public string ZoomInCommandText => _resourceService.GetString("View_ZoomIn") ?? "放大";
        public string ZoomOutCommandText => _resourceService.GetString("View_ZoomOut") ?? "缩小";
        public string FitPageCommandText => _resourceService.GetString("View_FitPage") ?? "适应页面";
        public string FitWidthCommandText => _resourceService.GetString("View_FitWidth") ?? "适应宽度";

        public string ToggleToolbarCommandText => "显示工具栏";
        public string ToggleSidebarCommandText => "显示侧边栏";
        public string ToggleStatusBarCommandText => "显示状态栏";

        public string SettingsCommandText => _resourceService.GetString("Settings_Title") ?? "设置";
        public string AnnotationsCommandText => "注释";
        public string AboutCommandText => _resourceService.GetString("Help_About") ?? "关于";

        public string RecentFilesHeader => "最近文件";
        public string ThumbnailsHeader => "缩略图";
        public string BookmarksHeader => "书签";
        public string WelcomeMessage => "打开PDF文件开始阅读";

        #endregion

        #region IDisposable实现

        /// <summary>
        /// 清理资源，防止内存泄漏
        /// </summary>
        public void Dispose()
        {
            // 取消事件订阅，防止内存泄漏
            _documentService.DocumentChanged -= OnDocumentChanged;
            _annotationService.AnnotationChanged -= OnAnnotationChanged;
            _resourceService.LanguageChanged -= OnLanguageChanged;
        }

        #endregion

        #region 集合属性

        public ObservableCollection<RecentFileItem> RecentFiles { get; } = new();
        public ObservableCollection<ThumbnailItem> Thumbnails { get; } = new();
        public ObservableCollection<BookmarkItem> Bookmarks { get; } = new();

        #endregion

        #region 命令

        public ICommand OpenFileCommand { get; private set; } = null!;
        public ICommand CloseFileCommand { get; private set; } = null!;
        public ICommand SaveCommand { get; private set; } = null!;
        public ICommand SaveAsCommand { get; private set; } = null!;
        public ICommand ExitCommand { get; private set; } = null!;

        public ICommand UndoCommand { get; private set; } = null!;
        public ICommand RedoCommand { get; private set; } = null!;
        public ICommand SelectAllCommand { get; private set; } = null!;

        public ICommand ZoomInCommand { get; private set; } = null!;
        public ICommand ZoomOutCommand { get; private set; } = null!;
        public ICommand FitPageCommand { get; private set; } = null!;
        public ICommand FitWidthCommand { get; private set; } = null!;

        public ICommand ToggleToolbarCommand { get; private set; } = null!;
        public ICommand ToggleSidebarCommand { get; private set; } = null!;
        public ICommand ToggleStatusBarCommand { get; private set; } = null!;

        public ICommand SettingsCommand { get; private set; } = null!;
        public ICommand AnnotationsCommand { get; private set; } = null!;
        public ICommand AboutCommand { get; private set; } = null!;

        public ICommand OpenRecentFileCommand { get; private set; } = null!;

        #endregion

        #region 命令实现

        private void InitializeCommands()
        {
            OpenFileCommand = new RelayCommand(async _ => await OpenFileAsync());
            CloseFileCommand = new RelayCommand(async _ => await CloseFileAsync(), _ => IsFileOpen);
            SaveCommand = new RelayCommand(async _ => await SaveAsync(), _ => IsFileOpen);
            SaveAsCommand = new RelayCommand(async _ => await SaveAsAsync(), _ => IsFileOpen);
            ExitCommand = new RelayCommand(_ => Exit());

            UndoCommand = new RelayCommand(_ => Undo(), _ => CanUndo);
            RedoCommand = new RelayCommand(_ => Redo(), _ => CanRedo);
            SelectAllCommand = new RelayCommand(_ => SelectAll(), _ => IsFileOpen);

            ZoomInCommand = new RelayCommand(_ => ZoomIn(), _ => IsFileOpen);
            ZoomOutCommand = new RelayCommand(_ => ZoomOut(), _ => IsFileOpen);
            FitPageCommand = new RelayCommand(_ => FitPage(), _ => IsFileOpen);
            FitWidthCommand = new RelayCommand(_ => FitWidth(), _ => IsFileOpen);

            ToggleToolbarCommand = new RelayCommand(_ => ShowToolbar = !ShowToolbar);
            ToggleSidebarCommand = new RelayCommand(_ => ShowSidebar = !ShowSidebar);
            ToggleStatusBarCommand = new RelayCommand(_ => ShowStatusBar = !ShowStatusBar);

            SettingsCommand = new RelayCommand(_ => OpenSettings());
            AnnotationsCommand = new RelayCommand(_ => OpenAnnotations(), _ => IsFileOpen);
            AboutCommand = new RelayCommand(_ => ShowAbout());

            OpenRecentFileCommand = new RelayCommand(async filePath => await OpenRecentFileAsync((string)filePath!));
        }

        #endregion

        #region 操作方法

        private async Task OpenFileAsync()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*",
                Title = "打开PDF文件"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                await OpenFileAsync(openFileDialog.FileName);
            }
        }

        private async Task OpenFileAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"文件不存在: {filePath}");

            try
            {
                StatusMessage = $"正在打开 {Path.GetFileName(filePath)}...";
                var document = await _documentService.OpenDocumentAsync(filePath);
                IsFileOpen = true;
                Title = $"{Path.GetFileName(filePath)} - LPDF 阅读器";
                StatusMessage = $"已打开 {Path.GetFileName(filePath)}";
                _documentService.AddRecentFile(filePath);
                UpdateRecentFiles();
            }
            catch (FileNotFoundException ex)
            {
                StatusMessage = $"文件不存在: {ex.Message}";
                IsFileOpen = false;
            }
            catch (UnauthorizedAccessException ex)
            {
                StatusMessage = $"没有访问权限: {ex.Message}";
                IsFileOpen = false;
            }
            catch (IOException ex)
            {
                StatusMessage = $"读取文件失败: {ex.Message}";
                IsFileOpen = false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"打开文件时发生错误: {ex.Message}";
                IsFileOpen = false;
            }
        }

        private async Task CloseFileAsync()
        {
            await _documentService.CloseDocumentAsync();
            IsFileOpen = false;
            Title = "LPDF 阅读器";
            StatusMessage = "文件已关闭";
        }

        private async Task SaveAsync()
        {
            if (!IsFileOpen)
            {
                StatusMessage = "没有打开的文件";
                return;
            }

            try
            {
                StatusMessage = "正在保存...";
                await _documentService.SaveDocumentAsync();
                StatusMessage = "文件已保存";
            }
            catch (UnauthorizedAccessException ex)
            {
                StatusMessage = $"没有保存权限: {ex.Message}";
            }
            catch (IOException ex)
            {
                StatusMessage = $"保存文件失败: {ex.Message}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"保存时发生错误: {ex.Message}";
            }
        }

        private async Task SaveAsAsync()
        {
            if (!IsFileOpen)
            {
                StatusMessage = "没有打开的文件";
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                Title = "另存为"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    StatusMessage = "正在保存...";
                    await _documentService.SaveDocumentAsAsync(saveFileDialog.FileName);
                    StatusMessage = $"文件已保存到 {saveFileDialog.FileName}";
                }
                catch (UnauthorizedAccessException ex)
                {
                    StatusMessage = $"没有保存权限: {ex.Message}";
                }
                catch (IOException ex)
                {
                    StatusMessage = $"保存文件失败: {ex.Message}";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"保存时发生错误: {ex.Message}";
                }
            }
        }

        private void Exit()
        {
            // 检查是否有未保存的更改
            if (IsFileOpen)
            {
                var result = MessageBox.Show(
                    "当前文档可能未保存，确定要退出吗？",
                    "退出确认",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.No)
                    return;
            }

            try
            {
                // 清理资源
                Dispose();

                // 关闭应用程序
                System.Windows.Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                StatusMessage = $"退出时发生错误: {ex.Message}";
            }
        }

        private void Undo()
        {
            // 实现撤销逻辑
            StatusMessage = "撤销操作";
        }

        private void Redo()
        {
            // 实现重做逻辑
            StatusMessage = "重做操作";
        }

        private void SelectAll()
        {
            // 实现全选逻辑
            StatusMessage = "全选";
        }

        private void ZoomIn()
        {
            ZoomLevel = Math.Min(ZoomLevel + 0.25, 3.0);
            StatusMessage = $"放大到 {ZoomLevel:P0}";
        }

        private void ZoomOut()
        {
            ZoomLevel = Math.Max(ZoomLevel - 0.25, 0.25);
            StatusMessage = $"缩小到 {ZoomLevel:P0}";
        }

        private void FitPage()
        {
            ZoomLevel = 1.0;
            StatusMessage = "适应页面";
        }

        private void FitWidth()
        {
            StatusMessage = "适应宽度";
        }

        private void OpenSettings()
        {
            StatusMessage = "打开设置";
            // TODO: 实现设置对话框
        }

        private void OpenAnnotations()
        {
            StatusMessage = "打开注释工具";
            // TODO: 实现注释工具面板
        }

        private void ShowAbout()
        {
            StatusMessage = "关于 LPDF 阅读器";
            // TODO: 实现关于对话框
        }

        private async Task OpenRecentFileAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                await OpenFileAsync(filePath);
            }
            else
            {
                StatusMessage = $"文件不存在: {filePath}";
                _documentService.RecentFiles.Remove(filePath);
                UpdateRecentFiles();
            }
        }

        #endregion

        #region 事件处理

        private void OnDocumentChanged(object? sender, DocumentChangedEventArgs e)
        {
            IsFileOpen = e.NewDocument != null;
            if (e.NewDocument != null)
            {
                UpdateThumbnails();
                UpdateBookmarks();
            }
        }

        private void OnAnnotationChanged(object? sender, AnnotationChangedEventArgs e)
        {
            StatusMessage = $"注释已{e.ChangeType}";
        }

        private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e)
        {
            // 触发所有本地化属性的更新
            OnPropertyChanged(nameof(FileMenuHeader));
            OnPropertyChanged(nameof(EditMenuHeader));
            OnPropertyChanged(nameof(ViewMenuHeader));
            OnPropertyChanged(nameof(ToolsMenuHeader));
            OnPropertyChanged(nameof(HelpMenuHeader));

            OnPropertyChanged(nameof(OpenFileCommandText));
            OnPropertyChanged(nameof(CloseFileCommandText));
            OnPropertyChanged(nameof(SaveCommandText));
            OnPropertyChanged(nameof(SaveAsCommandText));

            OnPropertyChanged(nameof(UndoCommandText));
            OnPropertyChanged(nameof(RedoCommandText));

            OnPropertyChanged(nameof(ZoomInCommandText));
            OnPropertyChanged(nameof(ZoomOutCommandText));
            OnPropertyChanged(nameof(FitPageCommandText));
            OnPropertyChanged(nameof(FitWidthCommandText));

            OnPropertyChanged(nameof(SettingsCommandText));
            OnPropertyChanged(nameof(AboutCommandText));

            OnPropertyChanged(nameof(WelcomeMessage));
        }

        #endregion

        #region 辅助方法

        private void LoadSettings()
        {
            var displaySettings = _settingsService.DisplaySettings;
            ShowToolbar = displaySettings.ShowToolbar;
            ShowSidebar = displaySettings.ShowSidebar;
            ShowStatusBar = displaySettings.ShowStatusBar;
            ZoomLevel = displaySettings.DefaultZoom;

            UpdateRecentFiles();
        }

        private void UpdateRecentFiles()
        {
            RecentFiles.Clear();
            foreach (var filePath in _documentService.RecentFiles.Take(10))
            {
                RecentFiles.Add(new RecentFileItem
                {
                    FilePath = filePath,
                    FileName = Path.GetFileName(filePath)
                });
            }
        }

        private void UpdateThumbnails()
        {
            Thumbnails.Clear();
            // TODO: 实现缩略图生成逻辑
            for (int i = 1; i <= 5; i++)
            {
                Thumbnails.Add(new ThumbnailItem
                {
                    PageNumber = i,
                    ThumbnailText = $"第 {i} 页"
                });
            }
        }

        private void UpdateBookmarks()
        {
            Bookmarks.Clear();
            // TODO: 实现书签加载逻辑
            Bookmarks.Add(new BookmarkItem { Title = "第一章", PageNumber = 1 });
            Bookmarks.Add(new BookmarkItem { Title = "第二章", PageNumber = 5 });
        }

        #endregion

        #region 数据模型

        public class RecentFileItem
        {
            public string FilePath { get; set; } = string.Empty;
            public string FileName { get; set; } = string.Empty;
        }

        public class ThumbnailItem
        {
            public int PageNumber { get; set; }
            public string ThumbnailText { get; set; } = string.Empty;
        }

        public class BookmarkItem
        {
            public string Title { get; set; } = string.Empty;
            public int PageNumber { get; set; }
        }

        #endregion
    }
}