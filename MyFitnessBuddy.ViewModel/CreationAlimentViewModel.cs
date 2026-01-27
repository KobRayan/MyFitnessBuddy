using MyFitnessBuddy.Data;
using System;
using System.Windows.Input;

namespace MyFitnessBuddy.ViewModel
{
    public class CreationAlimentViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;

        // Événement pour prévenir la Vue qu'on a fini (pour fermer la fenêtre)
        public Action? RequestClose { get; set; }
        public event Action? AlimentCreeAvecSucces;

        public CreationAlimentViewModel(AppDbContext context)
        {
            _context = context;
            SauvegarderAlimentCommand = new RelayCommand(SauvegarderAliment, CanSauvegarder);
            ReinitialiserFormulaireCommand = new RelayCommand(Reinitialiser);
        }

        

        private string _nom = string.Empty;
        public string NouvelAlimentNom
        {
            get => _nom;
            set { _nom = value; OnPropertyChanged(); SauvegarderAlimentCommand.RaiseCanExecuteChanged(); }
        }

        private double _poidsPortion = 100;
        public double NouvelAlimentPoidsPortion
        {
            get => _poidsPortion;
            set { _poidsPortion = value; OnPropertyChanged(); }
        }

        private double _calories;
        public double NouvelAlimentCalories
        {
            get => _calories;
            set { _calories = value; OnPropertyChanged(); }
        }

        private double _proteines;
        public double NouvelAlimentProteines
        {
            get => _proteines;
            set { _proteines = value; OnPropertyChanged(); }
        }

        private double _glucides;
        public double NouvelAlimentGlucides
        {
            get => _glucides;
            set { _glucides = value; OnPropertyChanged(); }
        }

        private double _lipides;
        public double NouvelAlimentLipides
        {
            get => _lipides;
            set { _lipides = value; OnPropertyChanged(); }
        }

        // --- COMMANDES ---

        public RelayCommand SauvegarderAlimentCommand { get; }
        public RelayCommand ReinitialiserFormulaireCommand { get; }

        // --- LOGIQUE ---

        private bool CanSauvegarder(object? obj)
        {
            return !string.IsNullOrWhiteSpace(NouvelAlimentNom);
        }

        private void SauvegarderAliment(object? obj)
        {
            var nouvelAliment = new Aliment
            {
                Nom = NouvelAlimentNom,
                PoidsPortion = NouvelAlimentPoidsPortion,
                Calories = NouvelAlimentCalories,
                Proteines = NouvelAlimentProteines,
                Glucides = NouvelAlimentGlucides,
                Lipides = NouvelAlimentLipides
            };

            _context.Aliments.Add(nouvelAliment);
            _context.SaveChanges();

            //CreationVM dit à MainVM que l'aliment a été ajouté
            AlimentCreeAvecSucces?.Invoke();
            RequestClose?.Invoke();
        }

        private void Reinitialiser(object? obj)
        {
            NouvelAlimentNom = string.Empty;
            NouvelAlimentPoidsPortion = 100;
            NouvelAlimentCalories = 0;
            NouvelAlimentProteines = 0;
            NouvelAlimentGlucides = 0;
            NouvelAlimentLipides = 0;
        }
    }
}