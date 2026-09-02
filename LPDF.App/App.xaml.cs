using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using LPDF.App.ViewModels;
using LPDF.App.Services;
using DispatcherUnhandledExceptionEventArgs = System.Windows.Threading.DispatcherUnhandledExceptionEventArgs;

namespace LPDF.App
{
    /// <summary>
    /// 应用程序主类 - 负责依赖注入配置和应用程序启动
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// 依赖注入服务提供者
        /// </summary>
        public static ServiceProvider ServiceProvider { get; private set; } = null!;

        /// <summary>
        /// 应用程序启动时的初始化
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 添加全局异常处理
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            DispatcherUnhandledException += OnDispatcherUnhandledException;

            try
            {
                // 配置依赖注入
                ConfigureServices();

                // 获取主窗口并显示
                var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"应用程序启动失败: {ex.Message}", "启动错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        /// <summary>
        /// 处理未处理的异常
        /// </summary>
        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            if (exception == null)
                return;

            if (e.IsTerminating)
            {
                MessageBox.Show($"应用程序遇到严重错误: {exception.Message}", "严重错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show($"应用程序遇到错误: {exception.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// 处理UI线程未处理的异常
        /// </summary>
        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"UI操作遇到错误: {e.Exception.Message}", "UI错误",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            e.Handled = true; // 防止应用程序崩溃
        }

        /// <summary>
        /// 配置依赖注入服务
        /// </summary>
        private void ConfigureServices()
        {
            var services = new ServiceCollection();

            // 配置应用程序设置
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            // 注册服务
            services.AddSingleton<IDocumentService, DocumentService>();
            services.AddSingleton<IAnnotationService, AnnotationService>();
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<IResourceService, ResourceService>();

            // 注册ViewModels
            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<DocumentViewModel>();
            services.AddTransient<SettingsViewModel>();

            // 注册Views
            services.AddTransient<MainWindow>();

            ServiceProvider = services.BuildServiceProvider();
        }

        /// <summary>
        /// 应用程序退出时的清理
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            ServiceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}