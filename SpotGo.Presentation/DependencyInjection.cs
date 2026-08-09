using SpotGo.Presentation.Middlewares;


namespace SpotGo.Presentation
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection service)
        {
            service.AddTransient<ExceptionHandlingMiddleware>();

            return service;
        }
    }
}
