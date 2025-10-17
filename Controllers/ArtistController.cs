using Microsoft.AspNetCore.Mvc;
using spotify_clone_dz.BLL.Dtos.Artist;
using spotify_clone_dz.BLL.Services.Artist;
using spotify_clone_dz.Extensions;

namespace spotify_clone_dz.Controllers
{
    [ApiController]
    [Route("api/artist")]
    public class ArtistController : ControllerBase
    {
        private readonly IArtistService _artistService;

        public ArtistController(IArtistService artistService)
        {
           _artistService = artistService; 
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateArtistDto dto)
        {
            var response = await _artistService.CreateAsync(dto);
            return this.ToActionResult(response);
        }
    }
}
