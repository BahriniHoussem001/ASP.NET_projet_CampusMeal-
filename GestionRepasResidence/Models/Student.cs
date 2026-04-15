using System.ComponentModel.DataAnnotations;

namespace GestionRepasResidence.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        [Display(Name = "Last Name")]

        public string Nom { get; set; }
        [Required]
        [Display(Name = "First Name")]
        public string Prenom { get; set; }
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
        [Required]
        [Display(Name = "Student Number")]
        public int NumeroEtudiant { get; set; }
        [Required]
        [Display(Name = "Room")]
        public string Chambre { get; set; }
        public ICollection<Reservation?> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Feedback>? Feedbacks { get; set; } = new List<Feedback>();
    }
}
