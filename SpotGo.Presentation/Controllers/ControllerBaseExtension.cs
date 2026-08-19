using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace SpotGo.Presentation.Controllers
{
    public static class ControllerBaseExtension
    {
        public static Guid GetUserIdFromClaims(this ControllerBase controller)
        {
            var userIdClaim = controller.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                               ?? controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("User ID not found in token");

            return Guid.Parse(userIdClaim);
        }
    }
}
