using spotify_clone_dz.BLL.Dtos.Track;

namespace spotify_clone_dz.BLL.Services.Track
{
    public interface ITrackService
    {
        Task<ServiceResponse> CreateAsync(CreateTrackDto dto, string audioFilePath);
        //Task<ServiceResponse> UpdateAsync(UpdateTrackDto dto);
        Task<ServiceResponse> DeleteAsync(string id);
        Task<ServiceResponse> GetByNameAsync(string name);
    }
}
