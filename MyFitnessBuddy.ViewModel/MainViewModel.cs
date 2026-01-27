using MyFitnessBuddy.Data;
using Microsoft.EntityFrameworkCore; // Important pour .Include()
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace MyFitnessBuddy.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;
        private readonly IDialogService _dialogService;

        private Objectifs _mesObjectifs;

        public MainViewModel(AppDbContext context, IDialogService dialogService)
        {
            _context = context;
            _dialogService = dialogService;

            // Initialisation des commandes
            AjouterAuJournalCommand = new RelayCommand(AjouterAuJournal, CanAjouterAuJournal);
            SupprimerDuJournalCommand = new RelayCommand(SupprimerDuJournal);
            InspecterAlimentCommand = new RelayCommand(InspecterAliment);
            OuvrirFenetreCreationCommand = new RelayCommand(OuvrirFenetreCreation);
            OuvrirFenetreObjectifsCommand = new RelayCommand(OuvrirFenetreObjectifs);

            // Chargement initial
            ChargerDonnees();
        }

        // Liste des aliments disponibles en BDD
        public ObservableCollection<Aliment> AlimentsDisponibles { get; set; } = new ObservableCollection<Aliment>();

        // Liste des choix de repas (Enum)
        public IEnumerable<TypeRepas> ListeDesRepas => Enum.GetValues(typeof(TypeRepas)).Cast<TypeRepas>();


        private Aliment _alimentSelectionne;
        public Aliment AlimentSelectionne
        {
            get => _alimentSelectionne;
            set
            {
                _alimentSelectionne = value;
                OnPropertyChanged();
                AjouterAuJournalCommand.RaiseCanExecuteChanged(); // MAJ le bouton d'ajout
            }
        }

        private TypeRepas _repasSelectionne;
        public TypeRepas RepasSelectionne
        {
            get => _repasSelectionne;
            set
            {
                _repasSelectionne = value;
                OnPropertyChanged();
            }
        }

        private double _nombrePortions = 1.0;
        public double NombrePortions
        {
            get => _nombrePortions;
            set
            {
                _nombrePortions = value;
                OnPropertyChanged();
            }
        }

        // ***************************** PROPRIETES DU JOURNAL ET TABLEAU DE BORD

        public ObservableCollection<AlimentConsommeViewModel> JournalAlimentaire { get; set; } = new ObservableCollection<AlimentConsommeViewModel>();

        // Objectifs (Pour l'instant en dur, plus tard via une table User ou Settings)
        public double ObjectifCalories => (_mesObjectifs?.Proteines ?? 0) * 4 + (_mesObjectifs?.Glucides ?? 0) * 4 + (_mesObjectifs?.Lipides ?? 0) * 9;
        public double ObjectifProteines => _mesObjectifs?.Proteines ?? 0;
        public double ObjectifGlucides => _mesObjectifs?.Glucides ?? 0;
        public double ObjectifLipides => _mesObjectifs?.Lipides ?? 0;


        // Totaux consommés calculés
        private double _totalCaloriesConsommees;
        public double TotalCaloriesConsommees
        {
            get => _totalCaloriesConsommees;
            set { _totalCaloriesConsommees = value; OnPropertyChanged(); }
        }

        private double _totalProteinesConsommees;
        public double TotalProteinesConsommees
        {
            get => _totalProteinesConsommees;
            set { _totalProteinesConsommees = value; OnPropertyChanged(); }
        }

        private double _totalGlucidesConsommes;
        public double TotalGlucidesConsommes
        {
            get => _totalGlucidesConsommes;
            set { _totalGlucidesConsommes = value; OnPropertyChanged(); }
        }

        private double _totalLipidesConsommes;
        public double TotalLipidesConsommes
        {
            get => _totalLipidesConsommes;
            set { _totalLipidesConsommes = value; OnPropertyChanged(); }
        }


        // --- COMMANDES ---

        public RelayCommand AjouterAuJournalCommand { get; }
        public RelayCommand SupprimerDuJournalCommand { get; }
        public RelayCommand InspecterAlimentCommand { get; }
        public RelayCommand OuvrirFenetreCreationCommand { get; }
        public RelayCommand OuvrirFenetreObjectifsCommand { get; }

        // --- LOGIQUE METIER ---

        private void ChargerDonnees()
        {
            _context.Database.EnsureCreated();

            _mesObjectifs = _context.ObjectifsUsers.FirstOrDefault();

            if (_mesObjectifs == null)
            {
                _mesObjectifs = new Objectifs
                {
                    Proteines = 216,
                    Glucides = 551,
                    Lipides = 115
                };
                _context.ObjectifsUsers.Add(_mesObjectifs);
                _context.SaveChanges();
            }

            var alimentsDb = _context.Aliments.ToList();
            AlimentsDisponibles.Clear();
            foreach (var a in alimentsDb) AlimentsDisponibles.Add(a);

            RafraichirJournal();
        }

        private void RafraichirJournal()
        {
            // On récupère tout ce qui a été mangé aujourd'hui
            var debutJournee = DateTime.Today;
            var finJournee = DateTime.Today.AddDays(1).AddTicks(-1);

            var journalDuJour = _context.Journal
                .Include(j => j.Aliment) // IMPORTANT : On charge l'objet Aliment lié !
                .Where(j => j.Date >= debutJournee && j.Date <= finJournee)
                .ToList();

            JournalAlimentaire.Clear();
            foreach (var item in journalDuJour)
            {
                JournalAlimentaire.Add(new AlimentConsommeViewModel(item));
            }

            RecalculerTotaux();
        }

        private void RecalculerTotaux()
        {
            double cal = 0, prot = 0, gluc = 0, lip = 0;

            foreach (var itemVM in JournalAlimentaire)
            {
                var item = itemVM.Model;
                if (item.Aliment != null)
                {
                    double ratio = item.PoidsConsomme / 100.0;
                    cal += item.Aliment.Calories * ratio;
                    prot += item.Aliment.Proteines * ratio;
                    gluc += item.Aliment.Glucides * ratio;
                    lip += item.Aliment.Lipides * ratio;
                }
            }

            TotalCaloriesConsommees = Math.Round(cal);
            TotalProteinesConsommees = Math.Round(prot);
            TotalGlucidesConsommes = Math.Round(gluc);
            TotalLipidesConsommes = Math.Round(lip);
        }

        // --- ACTIONS DES BOUTONS ---

        private bool CanAjouterAuJournal(object obj)
        {
            // On ne peut ajouter que si un aliment est sélectionné
            return AlimentSelectionne != null;
        }

        private void AjouterAuJournal(object obj)
        {
            if (AlimentSelectionne == null) return;

            // 1. Calcul du poids réel consommé
            double poidsReel = NombrePortions * AlimentSelectionne.PoidsPortion;

            // 2. Création de l'entité
            var nouvelleEntree = new AlimentConsomme
            {
                AlimentId = AlimentSelectionne.Id,
                Date = DateTime.Now,
                Repas = RepasSelectionne,
                PoidsConsomme = poidsReel
            };

            _context.Journal.Add(nouvelleEntree);
            _context.SaveChanges();

            // on lie l'objet Aliment manuellement à l'entrée qu'on vient de créer
            nouvelleEntree.Aliment = AlimentSelectionne;

            JournalAlimentaire.Add(new AlimentConsommeViewModel(nouvelleEntree));
            RecalculerTotaux();

            // Reset UI
            // NombrePortions = 1; // Optionnel : remettre à 1 après ajout
        }

        private void SupprimerDuJournal(object param)
        {
            if (param is AlimentConsommeViewModel itemASupprimer)
            {
                if (_dialogService.Confirm("Voulez-vous vraiment supprimer cet aliment ?", "Suppression"))
                {
                    _context.Journal.Remove(itemASupprimer.Model);
                    _context.SaveChanges();

                    JournalAlimentaire.Remove(itemASupprimer);
                    RecalculerTotaux();
                }
            }
        }

        // --- NAVIGATION & POPUPS (On utilise des Actions pour plus tard) ---

            // Définis ces Actions dans le VM, la Vue (MainWindow.xaml.cs) s'y abonnera.
        public Action<CreationAlimentViewModel>? RequestOpenCreationWindow { get; set; }
        public Action<ObjectifsViewModel>? RequestOpenObjectifsWindow { get; set; }
        public Action<EditionAlimentViewModel>? RequestOpenEditionWindow { get; set; }

        private void OuvrirFenetreCreation(object obj)
        {
            // 1. Le MainViewModel prépare le terrain
            var creationVm = new CreationAlimentViewModel(_context);
            // 2. Le MainViewModel écoute directement le résultat (C'est ICI la pureté MVVM !)
            // Dès que creationVm crie "Succès", MainViewModel lance son rafraîchissement.
            creationVm.AlimentCreeAvecSucces += () =>
            {
                this.RafraichirListeAliments();
            };

            // 3. On demande à la vue d'afficher ce ViewModel précis
            RequestOpenCreationWindow?.Invoke(creationVm);
        }

        private void OuvrirFenetreObjectifs(object obj)
        {
            var objectifsVM = new ObjectifsViewModel(_context, _mesObjectifs);
            objectifsVM.ObjectifsSauvegardes += () =>
            {
                OnPropertyChanged(nameof(ObjectifCalories));
                OnPropertyChanged(nameof(ObjectifProteines));
                OnPropertyChanged(nameof(ObjectifGlucides));
                OnPropertyChanged(nameof(ObjectifLipides));

                RecalculerTotaux();
            };

            RequestOpenObjectifsWindow?.Invoke(objectifsVM);
        }

        private void InspecterAliment(object? obj)
        {
            if (AlimentSelectionne != null)
            {
                var editionVm = new EditionAlimentViewModel(_context, _dialogService, AlimentSelectionne);

                editionVm.AlimentModifieOuSupprime += () =>
                {
                    RafraichirListeAliments();
                    RafraichirJournal();
                    AlimentSelectionne = null;
                };

                RequestOpenEditionWindow?.Invoke(editionVm);
            }
        }

        // Méthode publique appelée par la Vue quand la fenêtre de création se ferme
        // pour recharger la liste des aliments (au cas où on en a ajouté un nouveau)
        public void RafraichirListeAliments()
        {
            var alimentsDb = _context.Aliments.ToList();
            AlimentsDisponibles.Clear();
            foreach (var a in alimentsDb) AlimentsDisponibles.Add(a);
        }
    }
}