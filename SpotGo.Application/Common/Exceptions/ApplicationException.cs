using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotGo.Application.Common.Exceptions
{
    public abstract class ApplicationException(string title, string message) : Exception(message)
    {
        public string Title { get; } = title;
    }
}
