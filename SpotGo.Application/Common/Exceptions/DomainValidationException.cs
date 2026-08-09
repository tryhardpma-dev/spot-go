

namespace SpotGo.Application.Common.Exceptions
{
    public sealed class DomainValidationException(string message) 
        : ApplicationException("Domain Validation Expetion", message);
   
}
