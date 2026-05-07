using PhoneBook.Models;
using PhoneBook.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    /// <summary>
    /// ViewModel для списка контактов.
    /// Lifetime: Transient (новый экземпляр при каждом переходе).
    /// </summary>
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        private string _phone = string.Empty;
        private Contact _selectedContact;

        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        public Contact SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }

        public ContactsListViewModel(IDialogService dialogService, INavigationService navigationService)
        {
            _dialogService = dialogService;
            _navigationService = navigationService;

            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
            EditCommand = new RelayCommand<Contact>(EditContact, CanEditContact);
        }

        private void AddContact()
        {
            if (Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning("Контакт с таким номером уже существует!");
                return;
            }

            try
            {
                var newContact = new Contact(Name, Phone);
                Contacts.Add(newContact);
                Name = string.Empty;
                Phone = string.Empty;
                _dialogService.ShowInfo("Контакт успешно добавлен!");
            }
            catch (ArgumentException ex)
            {
                _dialogService.ShowError(ex.Message, "Ошибка ввода");
            }
        }

        private bool CanAddContact() => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);

        private void DeleteContact(Contact contactToDelete)
        {
            if (contactToDelete == null) return;

            bool confirmed = _dialogService.ShowConfirmation(
                $"Удалить контакт \"{contactToDelete.Name}\"?",
                "Подтверждение удаления");

            if (!confirmed) return;

            Contacts.Remove(contactToDelete);
            if (SelectedContact == contactToDelete)
                SelectedContact = null;
        }

        private bool CanDeleteContact(Contact contact) => contact != null;

        private void EditContact(Contact contact)
        {
            if (contact != null)
            {
                // Навигация к экрану редактирования с передачей контакта
                _navigationService.NavigateTo<ContactEditViewModel>(contact);
            }
        }

        private bool CanEditContact(Contact contact) => contact != null;
    }
}