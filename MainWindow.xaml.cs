using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows;
using MyFitnessBuddy.Data;
using MyFitnessBuddy.ViewModel;

namespace MyFitnessBuddy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            AppDbContext db = new AppDbContext();
            db.Database.EnsureCreated();

            // 2. Préparer le Service de Dialogue (pour les popups Message)
            IDialogService dialogService = new WpfDialogService();

            // 3. Créer le ViewModel en lui donnant ("injectant") ses dépendances
            MainViewModel vm = new MainViewModel(db, dialogService);

            // ============================================================
            // 4. NAVIGATION (Le lien entre le ViewModel et les Fenêtres)
            // ============================================================

            // Quand le ViewModel demande à ouvrir la fenêtre de création...
            vm.RequestOpenCreationWindow += () =>
            {
                CreationAlimentWindow fenetreCreation = new CreationAlimentWindow();

                // ASTUCE : On partage le MÊME ViewModel pour cette fenêtre !
                // Comme ça, la fenêtre de création peut remplir les variables du MainViewModel
                fenetreCreation.DataContext = vm;

                fenetreCreation.ShowDialog(); // Ouvre en mode bloquant
            };

            // Quand le ViewModel demande à ouvrir les objectifs...
            vm.RequestOpenObjectifsWindow += () =>
            {
                ObjectifsWindow fenetreObjectifs = new ObjectifsWindow();
                fenetreObjectifs.DataContext = vm; // On partage aussi le VM
                fenetreObjectifs.ShowDialog();
            };

            // 5. Lier le ViewModel à la Vue (Le DataBinding magique)
            this.DataContext = vm;
        }

    }
}