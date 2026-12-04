using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs
{
    public class ReviewCreateDTO
    {
        [Required(ErrorMessage = "Namn är ett krav")]
        public string ReviewerName { get; set; }
        [Required(ErrorMessage = "Kommentar är ett krav")]
        public string Comment { get; set; }
        [Required(ErrorMessage = "Rating"), Range(1, 5, ErrorMessage = "Rating får bara vara 1-5")]
        public int Rating { get; set; }
    }
}
