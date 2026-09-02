using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace LPDF.App.Services
{
    /// <summary>
    /// 设置服务实现 - 负责应用程序设置的管理和持久化
    /// </summary>
    public class SettingsService : ISettingsService
    {
        private readonly IConfiguration _configuration;
        private readonly string _settingsFilePath;
        private readonly Dictionary<string, object?> _settingsCache = new();
        private ApplicationSettings? _applicationSettings;
        private DisplaySettings? _displaySettings;
        private EditorSettings? _editorSettings;

        public ApplicationSettings ApplicationSettings => _applicationSettings ??= LoadApplicationSettings();
        public DisplaySettings DisplaySettings => _displaySettings ??= LoadDisplaySettings();
        public EditorSettings EditorSettings => _editorSettings ??= LoadEditorSettings();

        public event EventHandler<SettingChangedEventArgs>? SettingChanged;

        public SettingsService(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

            // 设置文件路径
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LPDF");

            if (!Directory.Exists(appDataPath))
            {
                Directory.CreateDirectory(appDataPath);
            }

            _settingsFilePath = Path.Combine(appDataPath, "settings.json");

            // 加载设置到缓存
            LoadSettingsToCache();
        }

        public T GetSetting<T>(string key, T defaultValue = default!)
        {
            if (_settingsCache.TryGetValue(key, out var value))
            {
                try
                {
                    if (value is T typedValue)
                        return typedValue;

                    // 尝试转换类型
                    return (T)Convert.ChangeType(value, typeof(T))!;
                }
                catch
                {
                    return defaultValue;
                }
            }

            return defaultValue;
        }

        public void SetSetting<T>(string key, T value)
        {
            var oldValue = _settingsCache.ContainsKey(key) ? _settingsCache[key] : null;
            _settingsCache[key] = value;

            OnSettingChanged(new SettingChangedEventArgs
            {
                Key = key,
                OldValue = oldValue,
                NewValue = value
            });
        }

        public async Task SaveSettingsAsync()
        {
            try
            {
                var settings = new
                {
                    ApplicationSettings,
                    DisplaySettings,
                    EditorSettings,
                    CustomSettings = _settingsCache
                };

                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                await File.WriteAllTextAsync(_settingsFilePath, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"保存设置失败: {ex.Message}", ex);
            }
        }

        public async Task LoadSettingsAsync()
        {
            try
            {
                if (!File.Exists(_settingsFilePath))
                {
                    // 如果设置文件不存在，从配置文件加载默认值
                    LoadDefaultSettings();
                    return;
                }

                var json = await File.ReadAllTextAsync(_settingsFilePath);
                var settings = JsonSerializer.Deserialize<JsonElement>(json);

                if (settings.ValueKind == JsonValueKind.Undefined || settings.ValueKind == JsonValueKind.Null)
                {
                    LoadDefaultSettings();
                    return;
                }

                // 加载应用程序设置
                if (settings.TryGetProperty("applicationSettings", out var appSettings))
                {
                    _applicationSettings = JsonSerializer.Deserialize<ApplicationSettings>(appSettings.GetRawText());
                }

                // 加载显示设置
                if (settings.TryGetProperty("displaySettings", out var dispSettings))
                {
                    _displaySettings = JsonSerializer.Deserialize<DisplaySettings>(dispSettings.GetRawText());
                }

                // 加载编辑器设置
                if (settings.TryGetProperty("editorSettings", out var editSettings))
                {
                    _editorSettings = JsonSerializer.Deserialize<EditorSettings>(editSettings.GetRawText());
                }

                // 加载自定义设置
                if (settings.TryGetProperty("customSettings", out var customSettings))
                {
                    LoadCustomSettings(customSettings);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"加载设置失败: {ex.Message}", ex);
            }
        }

        public async Task ResetSettingsAsync()
        {
            LoadDefaultSettings();
            await SaveSettingsAsync();

            // 清空缓存
            _settingsCache.Clear();

            OnSettingChanged(new SettingChangedEventArgs
            {
                Key = "All",
                OldValue = null,
                NewValue = null
            });
        }

        private void LoadSettingsToCache()
        {
            // 从配置文件加载默认设置到缓存
            LoadDefaultSettings();
        }

        private void LoadDefaultSettings()
        {
            try
            {
                // 从appsettings.json加载默认值
                var appSettings = _configuration.GetSection("ApplicationSettings");
                var displaySettings = _configuration.GetSection("DisplaySettings");
                var editorSettings = _configuration.GetSection("EditorSettings");

                _applicationSettings = new ApplicationSettings
                {
                    AppName = appSettings["AppName"] ?? "LPDF 阅读器",
                    Version = appSettings["Version"] ?? "1.0.0.0",
                    DefaultLanguage = appSettings["DefaultLanguage"] ?? "zh-CN",
                    DefaultTheme = appSettings["DefaultTheme"] ?? "Light",
                    AutoSave = bool.Parse(appSettings["AutoSave"] ?? "true"),
                    AutoSaveInterval = int.Parse(appSettings["AutoSaveInterval"] ?? "300000"),
                    RecentFilesMax = int.Parse(appSettings["RecentFilesMax"] ?? "10"),
                    EnableHardwareAcceleration = bool.Parse(appSettings["EnableHardwareAcceleration"] ?? "true"),
                    CacheSize = int.Parse(appSettings["CacheSize"] ?? "100")
                };

                _displaySettings = new DisplaySettings
                {
                    DefaultZoom = double.Parse(displaySettings["DefaultZoom"] ?? "1.0"),
                    ZoomMode = displaySettings["ZoomMode"] ?? "FitWidth",
                    PageLayout = displaySettings["PageLayout"] ?? "SinglePage",
                    ScrollPosition = displaySettings["ScrollPosition"] ?? "Top",
                    ShowToolbar = bool.Parse(displaySettings["ShowToolbar"] ?? "true"),
                    ShowSidebar = bool.Parse(displaySettings["ShowSidebar"] ?? "true"),
                    ShowStatusBar = bool.Parse(displaySettings["ShowStatusBar"] ?? "true")
                };

                _editorSettings = new EditorSettings
                {
                    EnableAnnotationTools = bool.Parse(editorSettings["EnableAnnotationTools"] ?? "true"),
                    EnableTextSelection = bool.Parse(editorSettings["EnableTextSelection"] ?? "true"),
                    EnableFormFilling = bool.Parse(editorSettings["EnableFormFilling"] ?? "true"),
                    AutoSaveAnnotations = bool.Parse(editorSettings["AutoSaveAnnotations"] ?? "true"),
                    AnnotationColor = editorSettings["AnnotationColor"] ?? "#FF0000",
                    AnnotationThickness = double.Parse(editorSettings["AnnotationThickness"] ?? "2.0"),
                    AnnotationFont = editorSettings["AnnotationFont"] ?? "Arial",
                    AnnotationFontSize = int.Parse(editorSettings["AnnotationFontSize"] ?? "12")
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"加载默认设置失败: {ex.Message}", ex);
            }
        }

        private ApplicationSettings LoadApplicationSettings()
        {
            if (_applicationSettings == null)
            {
                LoadDefaultSettings();
            }
            return _applicationSettings ?? new ApplicationSettings();
        }

        private DisplaySettings LoadDisplaySettings()
        {
            if (_displaySettings == null)
            {
                LoadDefaultSettings();
            }
            return _displaySettings ?? new DisplaySettings();
        }

        private EditorSettings LoadEditorSettings()
        {
            if (_editorSettings == null)
            {
                LoadDefaultSettings();
            }
            return _editorSettings ?? new EditorSettings();
        }

        private void LoadCustomSettings(JsonElement customSettings)
        {
            foreach (var property in customSettings.EnumerateObject())
            {
                _settingsCache[property.Name] = property.Value.ToString();
            }
        }

        private void OnSettingChanged(SettingChangedEventArgs e)
        {
            SettingChanged?.Invoke(this, e);
        }
    }
}