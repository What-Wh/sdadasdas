using Microsoft.AspNetCore.Mvc;
using spotify_clone_dz.BLL.Services;

namespace spotify_clone_dz.Extensions
{
    public static class ControllerBaseExtensions
    {
        public static IActionResult ToActionResult(this ControllerBase controller, ServiceResponse response)
        {
            return controller.StatusCode((int)response.StatusCode, response);
        }
    }
}
