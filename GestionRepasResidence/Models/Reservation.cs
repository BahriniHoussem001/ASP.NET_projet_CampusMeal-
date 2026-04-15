using System.ComponentModel.DataAnnotations;

namespace GestionRepasResidence.Models
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }
        [Required]
        [Display(Name = "Reservation Date")]
        public DateTime DateReservation { get; set; }
        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; }
        [Required]
        [Display(Name = "Student")]

        public int StudentId { get; set; }
        [Required]
        [Display(Name = "Presence Confirmed")]
        public bool PresenceConfirmed { get; set; }
        public Student? Student { get; set; }
        [Required]
        [Display(Name = "Menu")]
        public int MenuId { get; set; }
        public Menu? Menu { get; set; }

    }
}
