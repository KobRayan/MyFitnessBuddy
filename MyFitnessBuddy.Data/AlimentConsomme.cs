using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyFitnessBuddy.Data
{
    public class AlimentConsomme
    {
        [Key]
        public int Id { get; set; }

        
        [ForeignKey("Aliment")]
        public int AlimentId { get; set; }

        
        public DateTime Date { get; set; } = DateTime.Now;

        public TypeRepas Repas { get; set; }

        public double PoidsConsomme { get; set; } // Calculateur de portions


        #region Propriété de navigation
        [Required]
        public virtual Aliment Aliment { get; set; }
        #endregion
    }
}