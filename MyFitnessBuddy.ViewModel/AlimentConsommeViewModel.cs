using MyFitnessBuddy.Data;

namespace MyFitnessBuddy.ViewModel
{
    public class AlimentConsommeViewModel : ViewModelBase
    {
        private readonly AlimentConsomme _model;

        public AlimentConsommeViewModel(AlimentConsomme model)
        {
            _model = model;
        }

        public AlimentConsomme Model => _model;

        // Lecture seule pour l'affichage
        public string NomAliment => _model.Aliment?.Nom ?? "Inconnu";
        public TypeRepas TypeRepas => _model.Repas;
        public double NombrePortions => _model.PoidsConsomme / (_model.Aliment?.PoidsPortion ?? 100);

        public double CaloriesTotal
        {
            get
            {
                if (_model.Aliment == null) return 0;
                // Formule : (Poids mangé / 100) * Calories pour 100g
                return (_model.PoidsConsomme / 100.0) * _model.Aliment.Calories;
            }
        }

        // TODO : Autres MAcros
    }
}
