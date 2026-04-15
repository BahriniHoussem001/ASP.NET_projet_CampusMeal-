using System.ComponentModel.DataAnnotations;

namespace GestionRepasResidence.Models
{
    public class Meal
    {
        [Key]
        public int MealId { get; set; }
        [Required]
        [Display(Name = "Meal Name")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Required]
        [Display(Name = "Meal Type")]
        public string TypeRepas { get; set; }
        [Required]
        [Display(Name = "Available")]
        public bool Disponible { get; set; }
        public ICollection<Menu?> Menus { get; set; } = new List<Menu>();
    }
}
