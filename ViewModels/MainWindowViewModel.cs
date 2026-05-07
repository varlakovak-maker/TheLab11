using System.Windows.Input;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// ViewModel для главного окна (Shell).
    /// Управляет навигацией через меню.
    /// Lifetime: Singleton (окно одно на всё приложение).
    /// </summary>
    public class MainWindowViewModel
    {
        private readonly INavigationService _navigationService;

        public INavigationService NavigationService => _navigationService;

        public ICommand ShowContactsCommand { get; }
        public ICommand ShowAboutCommand { get; }

        public MainWindowViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            ShowContactsCommand = new RelayCommand(() => _navigationService.NavigateTo<ContactsListViewModel>());
            ShowAboutCommand = new RelayCommand(() => _navigationService.NavigateTo<AboutViewModel>());

            // При запуске открываем список контактов
            _navigationService.NavigateTo<ContactsListViewModel>();
        }
    }
}