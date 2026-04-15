using System.ComponentModel.DataAnnotations;

namespace GestionRepasResidence.Models
{
    public class Feedback
    {
        public int FeedbackId { get; set; }
        [Required]
        public string Commentaire { get; set; }
        public DateTime DateFeedback { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }
    }
}
