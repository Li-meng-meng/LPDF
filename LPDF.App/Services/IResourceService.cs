using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace LPDF.App.Services
{
    /// <summary>
    /// 资源服务接口 - 负责多语言资源和本地化字符串的管理
    /// </summary>
    public interface IResourceService
    {
        /// <summary>
        /// 获取本地化字符串
        /// </summary>
        /// <param name="key">资源键</param>
        /// <returns>本地化字符串</returns>
        string GetString(string key);

        /// <summary>
        /// 获取本地化字符串（带格式化）
        /// </summary>
        /// <param name="key">资源键</param>
        /// <param name="args">格式化参数</param>
        /// <returns>格式化后的本地化字符串</returns>
        string GetFormattedString(string key, params object[] args);

        /// <summary>
        /// 当前文化设置
        /// </summary>
        CultureInfo CurrentCulture { get; set; }

        /// <summary>
        /// 当前语言代码
        /// </summary>
        string CurrentLanguage { get; set; }

        /// <summary>
        /// 支持的语言列表
        /// </summary>
        IEnumerable<CultureInfo> SupportedLanguages { get; }

        /// <summary>
        /// 更改语言
        /// </summary>
        /// <param name="languageCode">语言代码（如"zh-CN", "en-US"）</param>
        Task ChangeLanguageAsync(string languageCode);

        /// <summary>
        /// 语言变更事件
        /// </summary>
        event EventHandler<LanguageChangedEventArgs>? LanguageChanged;

        /// <summary>
        /// 获取应用名称
        /// </summary>
        string AppName { get; }

        /// <summary>
        /// 获取菜单项字符串
        /// </summary>
        string GetMenuString(string menuKey);

        /// <summary>
        /// 获取对话框字符串
        /// </summary>
        string GetDialogString(string dialogKey);
    }

    /// <summary>
    /// 语言变更事件参数
    /// </summary>
    public class LanguageChangedEventArgs : EventArgs
    {
        public required string OldLanguage { get; set; }
        public required string NewLanguage { get; set; }
        public required CultureInfo NewCulture { get; set; }
    }
}