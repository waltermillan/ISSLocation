using API.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/map")]
public class MapController(IConfiguration configuration) : ControllerBase
{
    /// <summary>
    /// Map settings for the frontend. The key stays out of Git, but the browser needs it to download
    /// the map, so it is visible to users: restrict it by domain in the Geoapify dashboard.
    /// </summary>
    [HttpGet("config")]
    [ProducesResponseType<MapConfigDto>(StatusCodes.Status200OK)]
    public ActionResult<MapConfigDto> GetConfig()
    {
        var key = configuration["Geoapify:ApiKey"];
        return new MapConfigDto(string.IsNullOrWhiteSpace(key) ? null : key);
    }
}
