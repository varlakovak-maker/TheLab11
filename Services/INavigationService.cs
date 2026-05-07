namespace PhoneBook.Services
{
    /// <summary>
    /// Интерфейс сервиса навигации (ViewModel-First).
    /// Позволяет переключать текущую ViewModel в Shell.
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Текущая ViewModel, которая отображается в ContentControl.
        /// </summary>
        object CurrentViewModel { get; }

        /// <summary>
        /// Перейти к указанной ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel для перехода.</typeparam>
        /// <param name="parameter">Параметр, передаваемый через INavigationAware.</param>
        void NavigateTo<TViewModel>(object parameter = null) where TViewModel : class;
    }

    /// <summary>
    /// Интерфейс для ViewModel, которые хотят получать уведомления о навигации.
    /// </summary>
    public interface INavigationAware
    {
        /// <summary>
        /// Вызывается, когда на эту ViewModel перешли.
        /// </summary>
        /// <param name="parameter">Параметр, переданный в NavigateTo.</param>
        void OnNavigatedTo(object parameter);
    }
}