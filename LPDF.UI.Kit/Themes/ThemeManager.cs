using System;
using System.Windows;
using System.Windows.Resources;

namespace LPDF.UI.Kit.Themes
{
    /// <summary>
    /// Manages theme switching between Light and Dark themes for the LPDF UI Kit
    /// </summary>
    public static class ThemeManager
    {
        private const string LightThemeUri = "pack://application:,,,/LPDF.UI.Kit;component/Themes/Light.xaml";
        private const string DarkThemeUri = "pack://application:,,,/LPDF.UI.Kit;component/Themes/Dark.xaml";
        private const string GenericThemeUri = "pack://application:,,,/LPDF.UI.Kit;component/Themes/Generic.xaml";

        private static ResourceDictionary? _currentThemeDictionary;
        private static ResourceDictionary? _genericDictionary;

        /// <summary>
        /// Gets or sets the current application theme
        /// </summary>
        public static AppTheme CurrentTheme { get; private set; } = AppTheme.Light;

        /// <summary>
        /// Event raised when the theme changes
        /// </summary>
        public static event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

        /// <summary>
        /// Initialize the theme system with the specified theme
        /// </summary>
        public static void Initialize(AppTheme theme = AppTheme.Light)
        {
            if (Application.Current == null)
            {
                throw new InvalidOperationException("Application.Current is null. Theme manager must be initialized after Application creation.");
            }

            // Load generic theme resources
            _genericDictionary = new ResourceDictionary
            {
                Source = new Uri(GenericThemeUri, UriKind.RelativeOrAbsolute)
            };

            SetTheme(theme);
        }

        /// <summary>
        /// Set the current theme
        /// </summary>
        public static void SetTheme(AppTheme theme)
        {
            if (Application.Current == null)
            {
                throw new InvalidOperationException("Application.Current is null. Cannot set theme.");
            }

            // Remove existing theme dictionaries if any
            if (_currentThemeDictionary != null)
            {
                Application.Current.Resources.MergedDictionaries.Remove(_currentThemeDictionary);
            }

            if (_genericDictionary != null)
            {
                Application.Current.Resources.MergedDictionaries.Remove(_genericDictionary);
            }

            // Add generic theme
            _genericDictionary = new ResourceDictionary
            {
                Source = new Uri(GenericThemeUri, UriKind.RelativeOrAbsolute)
            };
            Application.Current.Resources.MergedDictionaries.Add(_genericDictionary);

            // Add specific theme
            var themeUri = theme == AppTheme.Light ? LightThemeUri : DarkThemeUri;
            _currentThemeDictionary = new ResourceDictionary
            {
                Source = new Uri(themeUri, UriKind.RelativeOrAbsolute)
            };
            Application.Current.Resources.MergedDictionaries.Add(_currentThemeDictionary);

            var oldTheme = CurrentTheme;
            CurrentTheme = theme;

            // Raise theme changed event
            ThemeChanged?.Invoke(null, new ThemeChangedEventArgs(oldTheme, theme));
        }

        /// <summary>
        /// Toggle between light and dark themes
        /// </summary>
        public static void ToggleTheme()
        {
            SetTheme(CurrentTheme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light);
        }
    }

    /// <summary>
    /// Available application themes
    /// </summary>
    public enum AppTheme
    {
        Light,
        Dark
    }

    /// <summary>
    /// Event arguments for theme changed event
    /// </summary>
    public class ThemeChangedEventArgs : EventArgs
    {
        public AppTheme OldTheme { get; }
        public AppTheme NewTheme { get; }

        public ThemeChangedEventArgs(AppTheme oldTheme, AppTheme newTheme)
        {
            OldTheme = oldTheme;
            NewTheme = newTheme;
        }
    }
}