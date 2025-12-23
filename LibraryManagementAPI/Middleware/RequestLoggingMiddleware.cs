using Microsoft.AspNetCore.Http;
using NLog;
using System.Threading.Tasks;

namespace LibraryManagementAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private static readonly Logger logger =
            LogManager.GetCurrentClassLogger();

        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Before controller
            logger.Info($"Request received: {context.Request.Method} {context.Request.Path}");

            await _next(context); // go to controller

            // After controller
            logger.Info($"Response sent with status code: {context.Response.StatusCode}");
        }
    }
}
