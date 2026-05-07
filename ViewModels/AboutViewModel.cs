namespace PhoneBook.ViewModels
{
    /// <summary>
    /// ViewModel для экрана "О программе".
    /// Lifetime: Transient.
    /// </summary>
    public class AboutViewModel : ObservableObject
    {
        public string AppName => "Телефонная книга MVVM";
        public string Version => "Версия 3.0 (ViewModel-First Navigation)";
        public string Description => "Лабораторная работа №11\nНавигация в MVVM-приложениях";
    }
}