using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Common.Exceptions
{
    public sealed class ProfileNotFoundException(string message) : ApplicationException("Profile Not Found", message)
    {
    }
}
