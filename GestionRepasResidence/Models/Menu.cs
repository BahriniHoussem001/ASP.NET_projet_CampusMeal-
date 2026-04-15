using System.ComponentModel.DataAnnotations;

namespace GestionRepasResidence.Models
{
    public class Menu
    {
        [Key]
        public int MenuId { get; set; }
        [Required]
        [Display(Name = "Menu Date")]
        public DateTime DateMenu { get; set; }
        [Required]
        [Display(Name = "Maximum Capacity")]
        public int CapaciteMax { get; set; }
        [Required]
        [Display(Name = "Meal")]

        public int MealId { get; set; }
        
        public Meal? Meal { get; set; }

        public ICollection<Reservation?> Reservations { get; set; } = new List<Reservation>();

    }
}
