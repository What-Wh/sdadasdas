using AutoMapper;
using spotify_clone_dz.BLL.Dtos.Track;
using spotify_clone_dz.BLL.Services.Storage;
using spotify_clone_dz.DAL.Entities;
using spotify_clone_dz.DAL.Repositories.Genre;
using spotify_clone_dz.DAL.Repositories.Track;
using System.Net;

namespace spotify_clone_dz.BLL.Services.Track
{
    public class TrackService : ITrackService
    {
        private readonly ITrackRepository _trackRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IStorageService _storageService;
        private readonly IMapper _mapper;

        public TrackService(ITrackRepository trackRepository, IMapper mapper, IGenreRepository genreRepository, IStorageService storageService)
        {
            _trackRepository = trackRepository;
            _mapper = mapper;
            _genreRepository = genreRepository;
            _storageService = storageService;
        }

        public async Task<ServiceResponse> CreateAsync(CreateTrackDto dto, string audioFilePath)
        {
            var entity = _mapper.Map<TrackEntity>(dto);

            var genre = await _genreRepository.GetByIdAsync(dto.GenreId);

            if (genre == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Жанр з id '{dto.GenreId}' не знайдено"
                };
            }

            entity.Genre = genre;

            var fileName = await _storageService.SaveAudioFileAsync(dto.AudioFile, audioFilePath);

            if (fileName == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.BadRequest,
                    Message = "Не вдалося зберегти файл"
                };
            }

            entity.AudioUrl = fileName;
            await _trackRepository.CreateAsync(entity);

            return new ServiceResponse
            {
                Message = $"Трек '{entity.Title}' додано"
            };
        }

        public async Task<ServiceResponse> DeleteAsync(string id)
        {
            var entity = await _trackRepository.GetByIdAsync(id);
            if (entity == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Трек з id '{id}' не знайдено"
                };
            }

            await _trackRepository.DeleteAsync(entity);

            return new ServiceResponse
            {
                Message = $"Трек '{entity.Title}' видалено"
            };
        }

        public async Task<ServiceResponse> GetByNameAsync(string name)
        {
            var entity = await _trackRepository.GetByNameAsync(name);

            if (entity == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.NotFound,
                    Message = $"Трек з id '{name}' не знайдено"
                };
            }

            var dto = _mapper.Map<TrackDto>(entity);
            return new ServiceResponse
            {
                Message = "Трек отримано",
                Payload = dto
            };
        }
    }
}
