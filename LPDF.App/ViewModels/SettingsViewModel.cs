using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using LPDF.App.Services;
using System.Globalization;

namespace LPDF.App.ViewModels
{
    /// <summary>
    /// 设置ViewModel - 负责应用程序设置的管理界面逻辑
    /// </summary>
    public class SettingsViewModel : ViewModelBase
    {
        private readonly ISettingsService _settingsService;
        private readonly IResourceService _resourceService;

        private int _selectedTabIndex = 0;
        private bool _isLoading = false;
        private string _statusMessage = "";

        #region 应用程序设置
        private string _defaultLanguage = "zh-CN";
        private string _defaultTheme = "Light";
        private bool _autoSave = true;
        private int _autoSaveInterval = 300000;
        private int _recentFilesMax = 10;
        private bool _enableHardwareAcceleration = true;
        #endregion

        #region 显示设置
        private double _defaultZoom = 1.0;
        private string _zoomMode = "FitWidth";
        private string _pageLayout = "SinglePage";
        private bool _showToolbar = true;
        private bool _showSidebar = true;
        private bool _showStatusBar = true;
        #endregion

        #region 编辑器设置
        private bool _enableAnnotationTools = true;
        private bool _enableTextSelection = true;
        private bool _enableFormFilling = true;
        private bool _autoSaveAnnotations = true;
        private string _annotationColor = "#FF0000";
        private double _annotationThickness = 2.0;
        private string _annotationFont = "Arial";
        private int _annotationFontSize = 12;
        #endregion

        public SettingsViewModel(
            ISettingsService settingsService,
            IResourceService resourceService)
        {
            _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
            _resourceService = resourceService ?? throw new ArgumentNullException(nameof(resourceService));

            // 订阅设置变更事件
            _settingsService.SettingChanged += OnSettingChanged;

            // 初始化命令
            InitializeCommands();

            // 加载当前设置
            LoadCurrentSettings();
        }

        #region 属性

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set => SetProperty(ref _selectedTabIndex, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // 应用程序设置属性
        public string DefaultLanguage
        {
            get => _defaultLanguage;
            set
            {
                if (SetProperty(ref _defaultLanguage, value))
                {
                    // 更新语言
                    Task.Run(async () => await _resourceService.ChangeLanguageAsync(value));
                }
            }
        }

        public string DefaultTheme
        {
            get => _defaultTheme;
            set => SetProperty(ref _defaultTheme, value);
        }

        public bool AutoSave
        {
            get => _autoSave;
            set => SetProperty(ref _autoSave, value);
        }

        public int AutoSaveInterval
        {
            get => _autoSaveInterval;
            set => SetProperty(ref _autoSaveInterval, value);
        }

        public int RecentFilesMax
        {
            get => _recentFilesMax;
            set => SetProperty(ref _recentFilesMax, Math.Clamp(value, 1, 20));
        }

        public bool EnableHardwareAcceleration
        {
            get => _enableHardwareAcceleration;
            set => SetProperty(ref _enableHardwareAcceleration, value);
        }

        // 显示设置属性
        public double DefaultZoom
        {
            get => _defaultZoom;
            set => SetProperty(ref _defaultZoom, Math.Clamp(value, 0.25, 3.0));
        }

        public string ZoomMode
        {
            get => _zoomMode;
            set => SetProperty(ref _zoomMode, value);
        }

        public string PageLayout
        {
            get => _pageLayout;
            set => SetProperty(ref _pageLayout, value);
        }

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

        // 编辑器设置属性
        public bool EnableAnnotationTools
        {
            get => _enableAnnotationTools;
            set => SetProperty(ref _enableAnnotationTools, value);
        }

        public bool EnableTextSelection
        {
            get => _enableTextSelection;
            set => SetProperty(ref _enableTextSelection, value);
        }

        public bool EnableFormFilling
        {
            get => _enableFormFilling;
            set => SetProperty(ref _enableFormFilling, value);
        }

        public bool AutoSaveAnnotations
        {
            get => _autoSaveAnnotations;
            set => SetProperty(ref _autoSaveAnnotations, value);
        }

        public string AnnotationColor
        {
            get => _annotationColor;
            set => SetProperty(ref _annotationColor, value);
        }

        public double AnnotationThickness
        {
            get => _annotationThickness;
            set => SetProperty(ref _annotationThickness, Math.Clamp(value, 1.0, 10.0));
        }

        public string AnnotationFont
        {
            get => _annotationFont;
            set => SetProperty(ref _annotationFont, value);
        }

        public int AnnotationFontSize
        {
            get => _annotationFontSize;
            set => SetProperty(ref _annotationFontSize, Math.Clamp(value, 8, 72));
        }

        #endregion

        #region 集合属性

        public ObservableCollection<string> SupportedLanguages { get; } = new()
        {
            "zh-CN",
            "en-US"
        };

        public ObservableCollection<string> SupportedThemes { get; } = new()
        {
            "Light",
            "Dark",
            "System"
        };

        public ObservableCollection<string> ZoomModes { get; } = new()
        {
            "FitPage",
            "FitWidth",
            "Custom"
        };

        public ObservableCollection<string> PageLayouts { get; } = new()
        {
            "SinglePage",
            "DoublePage",
            "Continuous"
        };

        public ObservableCollection<string> SystemFonts { get; } = new()
        {
            "Arial",
            "Segoe UI",
            "Microsoft YaHei UI",
            "SimSun",
            "KaiTi"
        };

        #endregion

        #region 命令

        public ICommand SaveCommand { get; private set; } = null!;
        public ICommand CancelCommand { get; private set; } = null!;
        public ICommand ResetCommand { get; private set; } = null!;
        public ICommand ApplyCommand { get; private set; } = null!;

        public ICommand BrowseCacheFolderCommand { get; private set; } = null!;
        public ICommand ClearCacheCommand { get; private set; } = null!;
        public ICommand ClearRecentFilesCommand { get; private set; } = null!;

        #endregion

        #region 命令实现

        private void InitializeCommands()
        {
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            CancelCommand = new RelayCommand(_ => Cancel());
            ResetCommand = new RelayCommand(async _ => await ResetAsync());
            ApplyCommand = new RelayCommand(async _ => await ApplyAsync());

            BrowseCacheFolderCommand = new RelayCommand(_ => BrowseCacheFolder());
            ClearCacheCommand = new RelayCommand(async _ => await ClearCacheAsync());
            ClearRecentFilesCommand = new RelayCommand(async _ => await ClearRecentFilesAsync());
        }

        #endregion

        #region 操作方法

        private async Task SaveAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "正在保存设置...";

                await ApplySettingsAsync();
                await _settingsService.SaveSettingsAsync();

                StatusMessage = "设置已保存";
                IsLoading = false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"保存设置失败: {ex.Message}";
                IsLoading = false;
            }
        }

        private void Cancel()
        {
            // 重新加载原始设置
            LoadCurrentSettings();
            StatusMessage = "已取消更改";
        }

        private async Task ResetAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "正在重置设置...";

                await _settingsService.ResetSettingsAsync();
                LoadCurrentSettings();

                StatusMessage = "设置已重置为默认值";
                IsLoading = false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"重置设置失败: {ex.Message}";
                IsLoading = false;
            }
        }

        private async Task ApplyAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "正在应用设置...";

                await ApplySettingsAsync();

                StatusMessage = "设置已应用";
                IsLoading = false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"应用设置失败: {ex.Message}";
                IsLoading = false;
            }
        }

        private async Task ApplySettingsAsync()
        {
            // 更新应用程序设置
            _settingsService.SetSetting("DefaultLanguage", DefaultLanguage);
            _settingsService.SetSetting("DefaultTheme", DefaultTheme);
            _settingsService.SetSetting("AutoSave", AutoSave);
            _settingsService.SetSetting("AutoSaveInterval", AutoSaveInterval);
            _settingsService.SetSetting("RecentFilesMax", RecentFilesMax);
            _settingsService.SetSetting("EnableHardwareAcceleration", EnableHardwareAcceleration);

            // 更新显示设置
            _settingsService.SetSetting("DefaultZoom", DefaultZoom);
            _settingsService.SetSetting("ZoomMode", ZoomMode);
            _settingsService.SetSetting("PageLayout", PageLayout);
            _settingsService.SetSetting("ShowToolbar", ShowToolbar);
            _settingsService.SetSetting("ShowSidebar", ShowSidebar);
            _settingsService.SetSetting("ShowStatusBar", ShowStatusBar);

            // 更新编辑器设置
            _settingsService.SetSetting("EnableAnnotationTools", EnableAnnotationTools);
            _settingsService.SetSetting("EnableTextSelection", EnableTextSelection);
            _settingsService.SetSetting("EnableFormFilling", EnableFormFilling);
            _settingsService.SetSetting("AutoSaveAnnotations", AutoSaveAnnotations);
            _settingsService.SetSetting("AnnotationColor", AnnotationColor);
            _settingsService.SetSetting("AnnotationThickness", AnnotationThickness);
            _settingsService.SetSetting("AnnotationFont", AnnotationFont);
            _settingsService.SetSetting("AnnotationFontSize", AnnotationFontSize);

            await Task.CompletedTask;
        }

        private void BrowseCacheFolder()
        {
            try
            {
                var cachePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LPDF", "Cache");

                if (Directory.Exists(cachePath))
                {
                    System.Diagnostics.Process.Start("explorer.exe", cachePath);
                }
                else
                {
                    StatusMessage = "缓存文件夹不存在";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"打开缓存文件夹失败: {ex.Message}";
            }
        }

        private async Task ClearCacheAsync()
        {
            try
            {
                var cachePath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LPDF", "Cache");

                if (Directory.Exists(cachePath))
                {
                    Directory.Delete(cachePath, true);
                    Directory.CreateDirectory(cachePath);

                    StatusMessage = "缓存已清除";
                }
                else
                {
                    StatusMessage = "缓存文件夹不存在";
                }

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                StatusMessage = $"清除缓存失败: {ex.Message}";
            }
        }

        private async Task ClearRecentFilesAsync()
        {
            try
            {
                _settingsService.SetSetting("RecentFiles", Array.Empty<string>());
                await _settingsService.SaveSettingsAsync();

                StatusMessage = "最近文件列表已清除";
            }
            catch (Exception ex)
            {
                StatusMessage = $"清除最近文件失败: {ex.Message}";
            }
        }

        #endregion

        #region 事件处理

        private void OnSettingChanged(object? sender, SettingChangedEventArgs e)
        {
            // 根据设置变更类型更新UI
            switch (e.Key)
            {
                case "DefaultLanguage":
                    OnPropertyChanged(nameof(DefaultLanguage));
                    break;
                case "DefaultTheme":
                    OnPropertyChanged(nameof(DefaultTheme));
                    break;
                // 其他设置项的处理...
            }
        }

        #endregion

        #region 辅助方法

        private void LoadCurrentSettings()
        {
            var appSettings = _settingsService.ApplicationSettings;
            var displaySettings = _settingsService.DisplaySettings;
            var editorSettings = _settingsService.EditorSettings;

            // 加载应用程序设置
            _defaultLanguage = appSettings.DefaultLanguage;
            _defaultTheme = appSettings.DefaultTheme;
            _autoSave = appSettings.AutoSave;
            _autoSaveInterval = appSettings.AutoSaveInterval;
            _recentFilesMax = appSettings.RecentFilesMax;
            _enableHardwareAcceleration = appSettings.EnableHardwareAcceleration;

            // 加载显示设置
            _defaultZoom = displaySettings.DefaultZoom;
            _zoomMode = displaySettings.ZoomMode;
            _pageLayout = displaySettings.PageLayout;
            _showToolbar = displaySettings.ShowToolbar;
            _showSidebar = displaySettings.ShowSidebar;
            _showStatusBar = displaySettings.ShowStatusBar;

            // 加载编辑器设置
            _enableAnnotationTools = editorSettings.EnableAnnotationTools;
            _enableTextSelection = editorSettings.EnableTextSelection;
            _enableFormFilling = editorSettings.EnableFormFilling;
            _autoSaveAnnotations = editorSettings.AutoSaveAnnotations;
            _annotationColor = editorSettings.AnnotationColor;
            _annotationThickness = editorSettings.AnnotationThickness;
            _annotationFont = editorSettings.AnnotationFont;
            _annotationFontSize = editorSettings.AnnotationFontSize;

            // 触发属性变更通知
            OnPropertyChanged(nameof(DefaultLanguage));
            OnPropertyChanged(nameof(DefaultTheme));
            OnPropertyChanged(nameof(AutoSave));
            OnPropertyChanged(nameof(AutoSaveInterval));
            OnPropertyChanged(nameof(RecentFilesMax));
            OnPropertyChanged(nameof(EnableHardwareAcceleration));

            OnPropertyChanged(nameof(DefaultZoom));
            OnPropertyChanged(nameof(ZoomMode));
            OnPropertyChanged(nameof(PageLayout));
            OnPropertyChanged(nameof(ShowToolbar));
            OnPropertyChanged(nameof(ShowSidebar));
            OnPropertyChanged(nameof(ShowStatusBar));

            OnPropertyChanged(nameof(EnableAnnotationTools));
            OnPropertyChanged(nameof(EnableTextSelection));
            OnPropertyChanged(nameof(EnableFormFilling));
            OnPropertyChanged(nameof(AutoSaveAnnotations));
            OnPropertyChanged(nameof(AnnotationColor));
            OnPropertyChanged(nameof(AnnotationThickness));
            OnPropertyChanged(nameof(AnnotationFont));
            OnPropertyChanged(nameof(AnnotationFontSize));
        }

        #endregion
    }
}