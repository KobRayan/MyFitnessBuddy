using MyFitnessBuddy.Data;
using System;

namespace MyFitnessBuddy.ViewModel
{
    public class EditionAlimentViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;
        private readonly Aliment _alimentOriginal; // L'aliment qu'on modifie
        private readonly IDialogService _dialogService;

        public Action? RequestClose { get; set; }
        public Action? AlimentModifieOuSupprime { get; set; }

        public EditionAlimentViewModel(AppDbContext context, IDialogService dialogService, Aliment alimentAEditer)
        {
            _context = context;
            _dialogService = dialogService;
            _alimentOriginal = alimentAEditer;

            // 1. On copie les valeurs de l'aliment dans nos propriétés pour l'affichage
            Nom = _alimentOriginal.Nom;
            PoidsPortion = _alimentOriginal.PoidsPortion;
            Calories = _alimentOriginal.Calories;
            Proteines = _alimentOriginal.Proteines;
            Glucides = _alimentOriginal.Glucides;
            Lipides = _alimentOriginal.Lipides;

            SauvegarderCommand = new RelayCommand(Sauvegarder);
            SupprimerCommand = new RelayCommand(Supprimer);
        }

        // --- PROPRIÉTÉS ---
        // (On utilise des champs privés pour la modification)

        private string _nom;
        public string Nom { get => _nom; set { _nom = value; OnPropertyChanged(); } }

        private double _poidsPortion;
        public double PoidsPortion { get => _poidsPortion; set { _poidsPortion = value; OnPropertyChanged(); } }

        private double _calories;
        public double Calories { get => _calories; set { _calories = value; OnPropertyChanged(); } }

        private double _proteines;
        public double Proteines { get => _proteines; set { _proteines = value; OnPropertyChanged(); } }

        private double _glucides;
        public double Glucides { get => _glucides; set { _glucides = value; OnPropertyChanged(); } }

        private double _lipides;
        public double Lipides { get => _lipides; set { _lipides = value; OnPropertyChanged(); } }


        // --- COMMANDES ---
        public RelayCommand SauvegarderCommand { get; }
        public RelayCommand SupprimerCommand { get; }

        // --- ACTIONS ---

        private void Sauvegarder(object? obj)
        {
            // Mise à jour de l'objet original
            _alimentOriginal.Nom = Nom;
            _alimentOriginal.PoidsPortion = PoidsPortion;
            _alimentOriginal.Calories = Calories;
            _alimentOriginal.Proteines = Proteines;
            _alimentOriginal.Glucides = Glucides;
            _alimentOriginal.Lipides = Lipides;

            // EF Core le sait déjà car on modifie l'objet suivi, mais Update() est sûr.
            _context.Aliments.Update(_alimentOriginal);
            _context.SaveChanges();

            AlimentModifieOuSupprime?.Invoke();
            RequestClose?.Invoke();
        }

        private void Supprimer(object? obj)
        {
            if (_dialogService.Confirm("Voulez-vous vraiment supprimer définitivement cet aliment de la base ?", "Attention"))
            {
                _context.Aliments.Remove(_alimentOriginal);
                _context.SaveChanges();

                AlimentModifieOuSupprime?.Invoke();
                RequestClose?.Invoke();
            }
        }
    }
}