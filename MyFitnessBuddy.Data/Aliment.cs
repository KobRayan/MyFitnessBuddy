using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyFitnessBuddy.Data
{
    public class Aliment
    {

        [Key] // Clé Primaire
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        // Infos nutritionnelles (PAr defaut pour 100g)
        [Required]
        public double Calories { get; set; }

        
        public double Proteines { get; set; }
        public double Glucides { get; set; }
        public double Lipides { get; set; }
        public double PoidsPortion { get; set; } = 100;

        #region Propriété de Navigation
        public virtual ICollection<AlimentConsomme> Consommations { get; set; } = new List<AlimentConsomme>();
        #endregion

        public override string ToString()
        {
            return $"{Nom} ({Calories} kcal/100g)";
        }
    }
}