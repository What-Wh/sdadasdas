using AutoMapper;
using spotify_clone_dz.BLL.Dtos.Artist;
using spotify_clone_dz.BLL.Services.Storage;
using spotify_clone_dz.DAL.Entities;
using spotify_clone_dz.DAL.Repositories.Artist;

namespace spotify_clone_dz.BLL.Services.Artist
{
    public class ArtistService : IArtistService
    {
        private readonly IArtistRepository _artistRepository;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;

        public ArtistService(IArtistRepository artistRepository, IMapper mapper, IStorageService storageService)
        {
            _artistRepository = artistRepository;
            _mapper = mapper;
            _storageService = storageService;
        }

        public async Task<ServiceResponse> CreateAsync(CreateArtistDto dto)
        {
            var entity = _mapper.Map<ArtistEntity>(dto);

            await _artistRepository.CreateAsync(entity);

            return new ServiceResponse
            {
                Message = $"Автор '{entity.Name}' додано"
            };
        }
    }
}
