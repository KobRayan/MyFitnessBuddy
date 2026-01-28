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
            MainViewModel mainVM = new MainViewModel(db, dialogService);

            // ============================================================
            // 4. NAVIGATION (Le lien entre le ViewModel et les Fenêtres)
            // ============================================================

            // Abonnement à l'event
            mainVM.RequestOpenCreationWindow += (vmEnfant) =>
            {
                CreationAlimentWindow fenetreCreation = new CreationAlimentWindow();

                var creationVm = new CreationAlimentViewModel(db);
                vmEnfant.RequestClose += () =>
                {
                    fenetreCreation.Close();
                };

                fenetreCreation.DataContext = vmEnfant;

                fenetreCreation.ShowDialog();

            };

            // Quand le ViewModel demande à ouvrir les objectifs...
            mainVM.RequestOpenObjectifsWindow += (objectifsVm) =>
            {
                ObjectifsWindow fenetreObjectifs = new ObjectifsWindow();
                objectifsVm.RequestClose += () => fenetreObjectifs.Close();
                fenetreObjectifs.DataContext = objectifsVm;

                fenetreObjectifs.ShowDialog();
            };

            mainVM.RequestOpenEditionWindow += (editionVm) =>
            {
                EditionAlimentWindow fenetreEdition = new EditionAlimentWindow();

                // On ferme la fenêtre quand le VM le demande
                editionVm.RequestClose += () =>
                {
                    fenetreEdition.Close();
                };

                fenetreEdition.DataContext = editionVm;
                fenetreEdition.ShowDialog();
            };

            // 5. Lier le ViewModel à la Vue (Le DataBinding magique)
            this.DataContext = mainVM;
        }

           
        

    }
}