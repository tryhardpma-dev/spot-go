using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Common.Exceptions
{
    public sealed class InvalidCredentialsException(string message)
        : ApplicationException("InvalidCredentials", message)
    {
    }
}
