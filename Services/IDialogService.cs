namespace PhoneBook.Services
{
    /// <summary>
    /// Интерфейс сервиса диалоговых окон.
    /// Абстрагирует ViewModel от конкретной реализации UI (MessageBox).
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Показывает информационное сообщение.
        /// </summary>
        void ShowInfo(string message, string title = "Информация");

        /// <summary>
        /// Показывает предупреждающее сообщение.
        /// </summary>
        void ShowWarning(string message, string title = "Предупреждение");

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        void ShowError(string message, string title = "Ошибка");

        /// <summary>
        /// Запрашивает подтверждение действия (Да/Нет).
        /// </summary>
        /// <returns>True — пользователь нажал "Да", False — "Нет" или закрыл окно.</returns>
        bool ShowConfirmation(string message, string title = "Подтверждение");
    }
}