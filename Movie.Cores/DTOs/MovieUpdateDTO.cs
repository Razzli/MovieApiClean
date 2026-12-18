using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs
{
    public class MovieUpdateDTO
    {
        [Required]
        public int Id { get; set; }
        public string? Title { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "År får inte vara negativ")]
        public int? Year { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Längd får inte vara negativ")]
        public int? Duration { get; set; }
        public string? Synopsis { get; set; }
        public string? Language { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Budget får inte vara negativ")]
        public int? Budget { get; set; }
        public string? Genre { get; set; }
    }
}
