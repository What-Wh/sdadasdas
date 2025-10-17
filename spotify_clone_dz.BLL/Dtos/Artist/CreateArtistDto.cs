using System.ComponentModel.DataAnnotations;

namespace spotify_clone_dz.BLL.Dtos.Artist
{
    public class CreateArtistDto
    {
        [Required(ErrorMessage = "Назва треку є обов'язковою")]
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime BirthDate  { get; set; }
    }
}
