using WebApp.Middleware;
namespace WebApp.Extension
{
    public static class MiddlewareExtension
    {
        public static IApplicationBuilder UseHttpcontextMiddlewareDemo(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<HttpcontextMiddleware>();
        }

        public static IApplicationBuilder UseLoggingMiddlewareDemo(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LoggingMiddleware>();
        }


    }
}
