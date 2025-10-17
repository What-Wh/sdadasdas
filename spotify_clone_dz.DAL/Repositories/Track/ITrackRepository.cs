using spotify_clone_dz.DAL.Entities;

namespace spotify_clone_dz.DAL.Repositories.Track
{
    public interface ITrackRepository
        : IGenericRepository<TrackEntity>
    {
        IQueryable<TrackEntity> Tracks { get; }
        Task<TrackEntity?> GetByNameAsync(string name);
    }
}
