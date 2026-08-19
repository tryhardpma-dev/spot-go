using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpotGo.Application.Profiles.Commands.UpdatePhoneNumberById;
using SpotGo.Application.Profiles.Queries.GetProfileById;
using SpotGo.Application.Profiles.Commands.UpdateRegionById;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;

namespace SpotGo.Presentation.Controllers.Profile
{
    [ApiController]
    [Route("api/profiles")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly ISender _sender;

        public ProfileController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("me")]
        public async Task<ActionResult> GetMyProfile(CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var query = new GetProfileRequest(userId);
            var profile = await _sender.Send(query, ct);

            return Ok(profile);
        }

        [HttpPatch("me/phone-number")]
        public async Task<IActionResult> UpdatePhoneNumber([FromBody] UpdatePhoneNumberRequest request, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdatePhoneNumberCommand(userId, request.phoneNumber);
            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPatch("me/region")]
        public async Task<IActionResult> UpdateRegion([FromBody] UpdateRegionRequest request, CancellationToken ct)
        {
            var userId = this.GetUserIdFromClaims();
            var command = new UpdateRegionCommand(userId, request.city, request.country);
            await _sender.Send(command, ct);
            return NoContent();
        }

    }
}
