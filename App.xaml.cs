using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Services;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // ========== Сервисы (Singleton) ==========
            // NavigationService — Singleton (один на всё приложение, хранит текущую ViewModel)
            services.AddSingleton<INavigationService, NavigationService>();
            // DialogService — Singleton (без состояния)
            services.AddSingleton<IDialogService, DialogService>();

            // ========== ViewModel экранов (Transient) ==========
            // Каждый экран получает новый экземпляр при навигации
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<ContactEditViewModel>();
            services.AddTransient<AboutViewModel>();

            // ========== Shell ViewModel (Singleton) ==========
            services.AddSingleton<MainWindowViewModel>();

            // ========== Главное окно (Singleton) ==========
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                window.DataContext = sp.GetRequiredService<MainWindowViewModel>();
                return window;
            });

            var serviceProvider = services.BuildServiceProvider();
            var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}