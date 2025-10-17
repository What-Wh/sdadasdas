using Microsoft.AspNetCore.Mvc;
using spotify_clone_dz.BLL.Dtos.Track;
using spotify_clone_dz.BLL.Services.Track;
using spotify_clone_dz.Extensions;

namespace spotify_clone_dz.Controllers
{
    [ApiController]
    [Route("api/track")]
    public class TrackController : ControllerBase
    {
        private readonly ITrackService _trackService;
        private readonly IWebHostEnvironment _environment;

        public TrackController(ITrackService trackService, IWebHostEnvironment environment)
        {
            _trackService = trackService;
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromForm] CreateTrackDto dto)
        {
            var rootPath = _environment.ContentRootPath;
            var audioPath = Path.Combine(rootPath, "storage", "audio");

            var response = await _trackService.CreateAsync(dto, audioPath);
            return this.ToActionResult(response);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync([FromQuery] string id)
        {
            var respose = await _trackService.DeleteAsync(id);
            return this.ToActionResult(respose);
        }

        [HttpGet("by-name")]
        public async Task<IActionResult> GetByNameAsync([FromQuery] string name)
        {
            var response = await _trackService.GetByNameAsync(name);
            return this.ToActionResult(response);
        }
    }
}
