using backend.Models;
using backend.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationsRepository _locationsRepository;
        public LocationsController(ILocationsRepository locationsRepository)
        {
            _locationsRepository = locationsRepository;
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateLocation([FromBody] LocationInput input)
        {
            var location = new Location
            {
                UserId = input.ID,
                Latitude = input.Coordinates.Latitude.ToDecimal(),
                Longitude = input.Coordinates.Longitude.ToDecimal(),
                LastUpdate = input.Time
            };

            await _locationsRepository.UpsertLocationAsync(location);
            return Ok();
        }

    }
}
