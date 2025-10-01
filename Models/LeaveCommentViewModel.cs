using System.ComponentModel.DataAnnotations;

namespace TuristickaAgencija.Models
{
    public class LeaveCommentViewModel
    {
        public int RezervacijaId { get; set; }   // ID rezervacije na osnovu koje ostavljamo komentar

        [Required]
        [StringLength(500, ErrorMessage = "Komentar ne može biti duži od 500 karaktera.")]
        public string Tekst { get; set; }

        [Range(1, 5, ErrorMessage = "Ocena mora biti između 1 i 5.")]
        public int Ocena { get; set; }
    }
}
