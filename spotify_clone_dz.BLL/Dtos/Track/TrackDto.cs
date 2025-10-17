using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace spotify_clone_dz.BLL.Dtos.Track
{
    public class TrackDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public IFormFile? AudioFile { get; set; }
        public string? PosterUrl { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? GenreId { get; set; }
    }
}
