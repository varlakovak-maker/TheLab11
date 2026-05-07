using System;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.ViewModels;

namespace PhoneBook.Services
{
    /// <summary>
    /// Реализация сервиса навигации.
    /// Lifetime: Singleton (один на всё приложение).
    /// </summary>
    public class NavigationService : ObservableObject, INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private object _currentViewModel;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public object CurrentViewModel
        {
            get => _currentViewModel;
            private set => Set(ref _currentViewModel, value);
        }

        public void NavigateTo<TViewModel>(object parameter = null) where TViewModel : class
        {
            // Получаем экземпляр ViewModel из DI-контейнера
            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();

            // Если ViewModel поддерживает INavigationAware — уведомляем её о навигации с передачей параметра
            if (viewModel is INavigationAware aware)
            {
                aware.OnNavigatedTo(parameter);
            }

            CurrentViewModel = viewModel;
        }
    }
}