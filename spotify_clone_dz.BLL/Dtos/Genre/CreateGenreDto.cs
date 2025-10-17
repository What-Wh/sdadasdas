using System.ComponentModel.DataAnnotations;

namespace spotify_clone_dz.BLL.Dtos.Genre
{
    public class CreateGenreDto
    {
        [Required(ErrorMessage = "Ім'я жанру є обов'язковим")]
        [MinLength(3, ErrorMessage = "Повинно бути мінімум 3 символи")]
        public required string Name { get; set; }
    }
}
