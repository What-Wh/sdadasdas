using Microsoft.AspNetCore.Http;

namespace spotify_clone_dz.BLL.Services.Storage
{
    public interface IStorageService
    {
        Task<string?> SaveAudioFileAsync(IFormFile audioFile, string folderPath);
    }
}
