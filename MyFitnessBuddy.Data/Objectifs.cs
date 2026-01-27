using System.ComponentModel.DataAnnotations;

namespace MyFitnessBuddy.Data
{
    public class Objectifs
    {
        [Key]
        public int Id { get; set; }
        public double Proteines { get; set; }
        public double Glucides { get; set; }
        public double Lipides { get; set; }
    }
}
