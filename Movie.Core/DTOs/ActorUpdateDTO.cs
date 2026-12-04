using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs
{
    public class ActorUpdateDTO
    {
        [Required(ErrorMessage = "Id är ett krav!")]
        public int Id { get; set; }
        public string Name { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Födelseår får inte vara negativ")]
        public int? BirthYear { get; set; }
    }
}
