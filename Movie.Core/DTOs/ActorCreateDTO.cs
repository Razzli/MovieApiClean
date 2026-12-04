using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs
{
    public class ActorCreateDTO
    {
        [Required(ErrorMessage = "Namn är ett krav!")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Födelseår är ett krav"), Range(0, int.MaxValue, ErrorMessage = "Födelseår får inte vara negativ")]
        public int BirthYear { get; set; }
    }
}
