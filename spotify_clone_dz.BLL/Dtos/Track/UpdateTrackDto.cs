using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace spotify_clone_dz.BLL.Dtos.Track
{
    public class UpdateTrackDto
    {
        [Required(ErrorMessage = "Поле 'Id' є обов'зяковим")]
        public required string Id { get; set; }
        [Required(ErrorMessage = "Назва треку є обов'язковою")]
        public required string Title { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage = "Аудіофайл є обов'язковим")]
        public required IFormFile AudioFile { get; set; }
        public string? PosterUrl { get; set; }
        public DateTime ReleaseDate { get; set; }
        [Required(ErrorMessage = "Жанр є обов'язковим")]
        public required string GenreId { get; set; }
    }
}
