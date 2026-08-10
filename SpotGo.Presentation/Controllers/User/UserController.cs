using Microsoft.AspNetCore.Mvc;
using MediatR;
using SpotGo.Application.Users.Commands.RegisterUser;
using SpotGo.Application.Users.Commands.LoginUser;
using SpotGo.Presentation.Controllers.Profile;
using SpotGo.Application.Users.Commands.UpdateEmail;
using SpotGo.Application.Users.Commands.UpdatePassword;

namespace SpotGo.Presentation.Controllers.User
{
    [ApiController]
    [Route("api/users")]
    public sealed class UserController : ControllerBase
    {
        private readonly ISender _sender;

        public UserController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserCommand command, CancellationToken ct)
        {
            var userId = await _sender.Send(command, ct);

            return CreatedAtAction(nameof(ProfileController.GetProfile), "Profile", new { userId }, new { Id = userId });
        }


        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginUserCommand command, CancellationToken ct)
        {
            var response = await _sender.Send(command, ct);

            return Ok(response);
        }

        [HttpPatch("{userId}/change-email")]
        public async Task<IActionResult> UpdateEmail(Guid userId, [FromBody] UpdateEmailRequest request, CancellationToken ct)
        {
            var command = new UpdateEmailCommand(userId, request.email);
            await _sender.Send(command, ct);
            return NoContent();
		}

        [HttpPatch("{userId}/change-password")]
        public async Task<IActionResult> UpdatePassword(Guid userId, [FromBody] UpdatePasswordRequest request, CancellationToken ct)
        {
            var command = new UpdatePasswordCommmand(userId, request.password);
            await _sender.Send(command, ct);
            return NoContent();
        }
    }
}
