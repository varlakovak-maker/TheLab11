using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace PhoneBook.Models
{
    public class Contact : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public Contact(string name, string phone)
        {
            if (!IsValidName(name))
                throw new ArgumentException("Имя не может быть пустым.");
            if (!IsValidPhone(phone))
                throw new ArgumentException("Номер телефона должен быть в формате +7XXXXXXXXXX или 10 цифр.");
            _name = name;
            _phone = phone;
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value && IsValidName(value))
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (_phone != value && IsValidPhone(value))
                {
                    _phone = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name);
        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            return Regex.IsMatch(phone, @"^\+7\d{10}$") || Regex.IsMatch(phone, @"^\d{10}$");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}