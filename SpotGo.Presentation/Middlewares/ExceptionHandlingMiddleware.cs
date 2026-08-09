using SpotGo.Application.Common.Exceptions;
using SpotGo.Application.Common.Interfaces;
namespace SpotGo.Presentation.Middlewares
{
    public sealed class ExceptionHandlingMiddleware : IMiddleware
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="next"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext httpContext, RequestDelegate next)
        {
            try
            {
                await next(httpContext);
            }
            catch (DomainValidationException ex)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (EmailAlreadyInUseException ex)
            {
                httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                await httpContext.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            catch (ProfileNotFoundException ex)
            { 
                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                await httpContext.Response.WriteAsJsonAsync(new { error = ex.Message });
            }
            



        }
    }
}
