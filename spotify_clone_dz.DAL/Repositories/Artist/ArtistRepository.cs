using spotify_clone_dz.DAL.Entities;

namespace spotify_clone_dz.DAL.Repositories.Artist
{
    public class ArtistRepository
        : GenericRepository<ArtistEntity>, IArtistRepository
    {
        public ArtistRepository(AppDbContext context) 
            : base(context) {}

    }
}
