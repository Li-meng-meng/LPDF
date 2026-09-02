using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LPDF.UI.Kit.Themes;

namespace LPDF.UI.Kit.Demo;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Initialize theme manager with Light theme
        ThemeManager.Initialize(AppTheme.Light);
    }

    private void OnLightThemeClick(object sender, RoutedEventArgs e)
    {
        ThemeManager.SetTheme(AppTheme.Light);
    }

    private void OnDarkThemeClick(object sender, RoutedEventArgs e)
    {
        ThemeManager.SetTheme(AppTheme.Dark);
    }
}