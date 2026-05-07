using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// ViewModel для редактирования контакта.
    /// Lifetime: Transient.
    /// Реализует INavigationAware для получения переданного контакта.
    /// </summary>
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;
        private Contact _contact;

        private string _editName;
        private string _editPhone;

        public string EditName
        {
            get => _editName;
            set
            {
                if (Set(ref _editName, value) && _contact != null)
                    _contact.Name = value;
            }
        }

        public string EditPhone
        {
            get => _editPhone;
            set
            {
                if (Set(ref _editPhone, value) && _contact != null)
                    _contact.Phone = value;
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(INavigationService navigationService, IDialogService dialogService)
        {
            _navigationService = navigationService;
            _dialogService = dialogService;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        public void OnNavigatedTo(object parameter)
        {
            if (parameter is Contact contact)
            {
                _contact = contact;
                EditName = contact.Name;
                EditPhone = contact.Phone;
            }
        }

        private void Save()
        {
            // Валидация перед сохранением
            if (string.IsNullOrWhiteSpace(EditName))
            {
                _dialogService.ShowWarning("Имя не может быть пустым!");
                return;
            }

            // Сохраняем изменения (уже сделано через сеттеры)
            _dialogService.ShowInfo("Контакт сохранён!");
            _navigationService.NavigateTo<ContactsListViewModel>();
        }

        private bool CanSave() => !string.IsNullOrWhiteSpace(EditName);

        private void Cancel()
        {
            _navigationService.NavigateTo<ContactsListViewModel>();
        }
    }
}