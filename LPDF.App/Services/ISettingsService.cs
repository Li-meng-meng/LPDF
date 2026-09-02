using System;
using System.Threading.Tasks;

namespace LPDF.App.Services
{
    /// <summary>
    /// 设置服务接口 - 负责应用程序设置的管理和持久化
    /// </summary>
    public interface ISettingsService
    {
        /// <summary>
        /// 获取设置值
        /// </summary>
        /// <typeparam name="T">设置类型</typeparam>
        /// <param name="key">设置键</param>
        /// <param name="defaultValue">默认值</param>
        T GetSetting<T>(string key, T defaultValue = default!);

        /// <summary>
        /// 设置值
        /// </summary>
        /// <param name="key">设置键</param>
        /// <param name="value">设置值</param>
        void SetSetting<T>(string key, T value);

        /// <summary>
        /// 保存设置到文件
        /// </summary>
        Task SaveSettingsAsync();

        /// <summary>
        /// 从文件加载设置
        /// </summary>
        Task LoadSettingsAsync();

        /// <summary>
        /// 重置设置为默认值
        /// </summary>
        Task ResetSettingsAsync();

        /// <summary>
        /// 设置变更事件
        /// </summary>
        event EventHandler<SettingChangedEventArgs>? SettingChanged;

        /// <summary>
        /// 获取应用程序设置
        /// </summary>
        ApplicationSettings ApplicationSettings { get; }

        /// <summary>
        /// 获取显示设置
        /// </summary>
        DisplaySettings DisplaySettings { get; }

        /// <summary>
        /// 获取编辑器设置
        /// </summary>
        EditorSettings EditorSettings { get; }
    }

    /// <summary>
    /// 设置变更事件参数
    /// </summary>
    public class SettingChangedEventArgs : EventArgs
    {
        public required string Key { get; set; }
        public object? OldValue { get; set; }
        public object? NewValue { get; set; }
    }

    /// <summary>
    /// 应用程序设置
    /// </summary>
    public class ApplicationSettings
    {
        public string AppName { get; set; } = "LPDF 阅读器";
        public string Version { get; set; } = "1.0.0.0";
        public string DefaultLanguage { get; set; } = "zh-CN";
        public string DefaultTheme { get; set; } = "Light";
        public bool AutoSave { get; set; } = true;
        public int AutoSaveInterval { get; set; } = 300000; // 5分钟
        public int RecentFilesMax { get; set; } = 10;
        public bool EnableHardwareAcceleration { get; set; } = true;
        public int CacheSize { get; set; } = 100;
    }

    /// <summary>
    /// 显示设置
    /// </summary>
    public class DisplaySettings
    {
        public double DefaultZoom { get; set; } = 1.0;
        public string ZoomMode { get; set; } = "FitWidth";
        public string PageLayout { get; set; } = "SinglePage";
        public string ScrollPosition { get; set; } = "Top";
        public bool ShowToolbar { get; set; } = true;
        public bool ShowSidebar { get; set; } = true;
        public bool ShowStatusBar { get; set; } = true;
    }

    /// <summary>
    /// 编辑器设置
    /// </summary>
    public class EditorSettings
    {
        public bool EnableAnnotationTools { get; set; } = true;
        public bool EnableTextSelection { get; set; } = true;
        public bool EnableFormFilling { get; set; } = true;
        public bool AutoSaveAnnotations { get; set; } = true;
        public string AnnotationColor { get; set; } = "#FF0000";
        public double AnnotationThickness { get; set; } = 2.0;
        public string AnnotationFont { get; set; } = "Arial";
        public int AnnotationFontSize { get; set; } = 12;
    }
}