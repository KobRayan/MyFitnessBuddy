using MyFitnessBuddy.Data;

namespace MyFitnessBuddy.ViewModel
{
    public class ObjectifsViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;
        private readonly Objectifs _objectifs;

        // Événement pour  MainViewModel
        public event Action? ObjectifsSauvegardes;
        public Action? RequestClose { get; set; }

        public ObjectifsViewModel(AppDbContext context, Objectifs objectifs)
        {
            _context = context;
            _objectifs = objectifs;
            SauvegarderObjectifsCommand = new RelayCommand(Sauvegarder);
        }

        public double ObjectifProteines
        {
            get => _objectifs.Proteines;
            set
            {
                _objectifs.Proteines = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ObjectifCaloriesCalcule));
            }
        }

        public double ObjectifGlucides
        {
            get => _objectifs.Glucides;
            set
            {
                _objectifs.Glucides = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ObjectifCaloriesCalcule));
            }
        }

        public double ObjectifLipides
        {
            get => _objectifs.Lipides;
            set
            {
                _objectifs.Lipides = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ObjectifCaloriesCalcule));
            }
        }

        public double ObjectifCaloriesCalcule =>
            (_objectifs.Proteines * 4) +
            (_objectifs.Glucides * 4) +
            (_objectifs.Lipides * 9);

        public RelayCommand SauvegarderObjectifsCommand { get; }

        private void Sauvegarder(object? obj)
        {
            _context.SaveChanges();
            ObjectifsSauvegardes?.Invoke();
            RequestClose?.Invoke();
        }
    }
}