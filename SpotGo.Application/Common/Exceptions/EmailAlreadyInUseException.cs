using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Common.Exceptions
{
    public sealed class EmailAlreadyInUseException(string email)
        : ApplicationException("Conflict", $"The email '{email}' is already registered.");
}
