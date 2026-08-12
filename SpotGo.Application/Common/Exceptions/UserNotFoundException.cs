using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Common.Exceptions
{
	public sealed class UserNotFoundException(string message) : ApplicationException("User Not Found", message)
	{
	}
}
