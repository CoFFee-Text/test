using laba10.Models;
using laba10.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace laba10.ViewModels
{
    public class MainViewModel : ObservableObject // ViewModel
    {
        // Коллекция контактов
        public ObservableCollection<ContactModel> Contacts { get; }

        private readonly IDialogService _dialogService;

        private string _contactName = string.Empty;
        private string _contactPhoneNum = string.Empty;
        public string ContactName
        {
            get => _contactName;
            set => Set(ref _contactName, value);
        }
        public string ContactPhoneNum
        {
            get => _contactPhoneNum;
            set => Set(ref _contactPhoneNum, value);
        }

        private ContactModel? _selectedContact;
        public ContactModel? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }
        // Команды
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel(IDialogService dialogService)
        {
            Contacts = new ObservableCollection<ContactModel>();
            AddCommand = new RelayCommand(AddContact, () => CanAddContact());
            DeleteCommand = new RelayCommand(DeleteContact, () => CanDeleteContact());

            _dialogService = dialogService;
        }

        // методы
        private void AddContact()
        {        
            // Проверка на дубликат по номеру телефона
            if (Contacts.Any(c => c.ContactPhoneNum == ContactPhoneNum))
            {
                _dialogService.ShowWarning("A contact with this number already exists!");
                return;
            }

            if (ContactModel.Validate(ContactName, ContactPhoneNum))
            {
                Contacts.Add(new ContactModel(ContactName, ContactPhoneNum));
                _dialogService.ShowInfo("Contact added");

                ContactName = string.Empty;
                ContactPhoneNum = string.Empty;
            }
        }
        private bool CanAddContact()
        {
            return ContactModel.Validate(ContactName, ContactPhoneNum);
        }
        private void DeleteContact()
        {
            if (SelectedContact == null)
                return;

            bool confirmed = _dialogService.ShowConfirmation($"Do you really want to delete the contact\"{SelectedContact.ContactName}\"?");

            if (confirmed)
            {
                Contacts.Remove(SelectedContact);
                _dialogService.ShowInfo("Contact successfully deleted");
            }
        }
        private bool CanDeleteContact()
        {
            return SelectedContact != null;
        }
    }
}
