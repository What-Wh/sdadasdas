using spotify_clone_dz.DAL.Entities;

namespace spotify_clone_dz.DAL.Repositories.Genre
{
    public interface IGenreRepository
        : IGenericRepository<GenreEntity>
    {
        IQueryable<GenreEntity> Genres { get; }
        Task<GenreEntity?> GetByNameAsync(string name);
        Task<bool> IsExistsAsync(string name);
    }
}
