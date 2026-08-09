using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpotGo.Application.Profiles.Commands.UpdatePhoneNumberById;
using SpotGo.Application.Profiles.Queries.GetProfileById;
using SpotGo.Application.Profiles.Commands.UpdateRegionById;

namespace SpotGo.Presentation.Controllers.Profile
{
    [ApiController]
    [Route("api/profiles")]
    public class ProfileController : ControllerBase
    {
        private readonly ISender _sender;

        public ProfileController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult> GetProfile([FromRoute] Guid userId, CancellationToken ct)
        {
            var query = new GetProfileRequest(userId);
            var profile = await _sender.Send(query, ct);

            return Ok(profile);
        }

        [HttpPatch("{userId}/phone-number")]
        public async Task<IActionResult> UpdatePhoneNumber(Guid userId, [FromBody] UpdatePhoneNumberRequest request, CancellationToken ct)
        {
            var command = new UpdatePhoneNumberCommand(userId, request.phoneNumber);
            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPatch("{userId}/region")]
        public async Task<IActionResult> UpdateRegion(Guid userId, [FromBody] UpdateRegionRequest request, CancellationToken ct)
        {
            var command = new UpdateRegionCommand(userId, request.city, request.country);
            await _sender.Send(command, ct);
            return NoContent();
        }
    

    }
}
