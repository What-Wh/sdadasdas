using Microsoft.EntityFrameworkCore;
using spotify_clone_dz.DAL.Entities;

namespace spotify_clone_dz.DAL.Repositories.Track
{
    public class TrackRepository
         : GenericRepository<TrackEntity>, ITrackRepository
    {
        public TrackRepository(AppDbContext context)
            : base(context) { }

        public IQueryable<TrackEntity> Tracks => GetAll();
        public async Task<TrackEntity?> GetByNameAsync(string name)
        {
            return await Tracks
                .FirstOrDefaultAsync(x => x.Title.ToUpper() == name.ToUpper());
        }
    }
}
