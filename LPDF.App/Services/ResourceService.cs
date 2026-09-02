using System;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;
using System.Threading.Tasks;

namespace LPDF.App.Services
{
    /// <summary>
    /// 资源服务实现 - 负责多语言资源和本地化字符串的管理
    /// </summary>
    public class ResourceService : IResourceService
    {
        private readonly ResourceManager _resourceManager;
        private CultureInfo _currentCulture;
        private string _currentLanguage = "zh-CN";

        private static readonly CultureInfo[] SupportedCultures = new[]
        {
            new CultureInfo("zh-CN"), // 简体中文
            new CultureInfo("en-US")  // 英文
        };

        public ResourceService()
        {
            // 初始化资源管理器
            _resourceManager = new ResourceManager("LPDF.App.Resources.Strings", typeof(ResourceService).Assembly);

            // 设置默认语言
            _currentCulture = CultureInfo.CurrentUICulture;
            _currentLanguage = _currentCulture.Name;

            // 如果当前语言不支持，使用默认语言
            if (!SupportedCultures.Contains(_currentCulture))
            {
                _currentCulture = SupportedCultures[0]; // 默认使用简体中文
                _currentLanguage = _currentCulture.Name;
            }
        }

        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (!SupportedCultures.Contains(value))
                    throw new ArgumentException($"不支持的语言: {value.Name}");

                var oldLanguage = _currentLanguage;
                _currentCulture = value;
                _currentLanguage = value.Name;

                // 设置当前UI文化
                CultureInfo.CurrentUICulture = value;
                CultureInfo.CurrentCulture = value;

                OnLanguageChanged(new LanguageChangedEventArgs
                {
                    OldLanguage = oldLanguage,
                    NewLanguage = _currentLanguage,
                    NewCulture = value
                });
            }
        }

        public string CurrentLanguage
        {
            get => _currentLanguage;
            set => CurrentCulture = new CultureInfo(value);
        }

        public IEnumerable<CultureInfo> SupportedLanguages => SupportedCultures;

        public string GetString(string key)
        {
            try
            {
                var value = _resourceManager.GetString(key, _currentCulture);
                return value ?? key;
            }
            catch
            {
                return key;
            }
        }

        public string GetFormattedString(string key, params object[] args)
        {
            var format = GetString(key);
            try
            {
                return string.Format(_currentCulture, format, args);
            }
            catch
            {
                return string.Format(format, args);
            }
        }

        public Task ChangeLanguageAsync(string languageCode)
        {
            return Task.Run(() =>
            {
                CurrentLanguage = languageCode;
            });
        }

        public string AppName => GetString("AppName");

        public string GetMenuString(string menuKey)
        {
            return GetString($"Menu_{menuKey}");
        }

        public string GetDialogString(string dialogKey)
        {
            return GetString($"Dialog_{dialogKey}");
        }

        public event EventHandler<LanguageChangedEventArgs>? LanguageChanged;

        private void OnLanguageChanged(LanguageChangedEventArgs e)
        {
            LanguageChanged?.Invoke(this, e);
        }
    }
}