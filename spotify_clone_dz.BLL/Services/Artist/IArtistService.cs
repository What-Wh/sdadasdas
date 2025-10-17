using spotify_clone_dz.BLL.Dtos.Artist;

namespace spotify_clone_dz.BLL.Services.Artist
{
    public interface IArtistService
    {
        Task<ServiceResponse> CreateAsync(CreateArtistDto createArtistDto);
    }
}
