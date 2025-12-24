using GiveAid.Application.Interfaces.Logging;
using System.Diagnostics;

namespace GiveAid.Web.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Resolve scoped logger per request
            var logger = context.RequestServices.GetRequiredService<IAppLogger<RequestResponseLoggingMiddleware>>();

            var stopwatch = Stopwatch.StartNew();
            var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var method = context.Request.Method;
            var path = context.Request.Path;

            logger.LogInformation($">>> REQUEST: {method} {path} | Client: {clientIp}");

            try
            {
                await _next(context);
                stopwatch.Stop();

                logger.LogInformation($"<<< RESPONSE: {method} {path} | Status: {context.Response.StatusCode} | {stopwatch.ElapsedMilliseconds}ms | Client: {clientIp}");
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogError(ex, $"!!! EXCEPTION: {method} {path} | Client: {clientIp}");
                throw;
            }
        }
    }
}
