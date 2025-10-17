using System.ComponentModel.DataAnnotations;

namespace spotify_clone_dz.BLL.Dtos.Track
{
    internal class DeleteTrackDto
    {
        [Required(ErrorMessage = "Поле 'Id' є обов'зяковим")]
        public required string Id { get; set; }
    }
}
