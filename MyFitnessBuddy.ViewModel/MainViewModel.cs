using MyFitnessBuddy.Data;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace MyFitnessBuddy.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        // Dependencies injected via the constructor
        private readonly AppDbContext _db;
        private readonly IDialogService _dialogService;

        
      
        // 2. Selection: The item currently selected in the ListBox.
        private ContactViewModel _selectedContact;
        public ContactViewModel SelectedContact
        {
            get { return _selectedContact; }
            set { _selectedContact = value; OnPropertyChanged(); }
        }

        // 3. The List: A collection of ViewModels to display in the UI.
        // We use ObservableCollection so the UI updates automatically when items are added/removed.
        public ObservableCollection<ContactViewModel> ListeContacts { get; set; }

        // Helper for the ComboBox to display enum values
        public IEnumerable<CategorieContact> CategoriesOptions
        {
            get { return Enum.GetValues(typeof(CategorieContact)).Cast<CategorieContact>(); }
        }

        // --- COMMANDS ---

        public RelayCommand AjouterCommand { get; }
        public RelayCommand SupprimerCommand { get; }
        public RelayCommand ReinitialiserCommand { get; }

        // --- CONSTRUCTOR ---
        // We receive the Database Context and Dialog Service here (Dependency Injection).
        public MainViewModel(AppDbContext context, IDialogService dialogService)
        {
            _db = context;
            _dialogService = dialogService;

        }

       

    }
}