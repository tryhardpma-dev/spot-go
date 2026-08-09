using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Users.Commands.LoginUser
{
    public sealed record LoginUserResponse(
        Guid Id,
        string token);
}
