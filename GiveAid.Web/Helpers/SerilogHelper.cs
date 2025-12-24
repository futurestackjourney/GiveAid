using Serilog;
using Serilog.Context;

namespace GiveAid.Web.Helpers
{
    public static class SerilogHelper
    {
        // Use Serilog.ILogger explicitly
        private static readonly Serilog.ILogger _logger = Log.ForContext("Source", "GiveAid");

        public static void LogRequest(string method, string path, string query, string clientIp)
        {
            using (LogContext.PushProperty("LogType", "Request"))
            {
                _logger.Information(
                    ">>> REQUEST: {Method} {Path}{Query} | Client: {ClientIP}",
                    method, path, query, clientIp);
            }
        }

        public static void LogResponse(string method, string path, int statusCode, long duration, string clientIp)
        {
            using (LogContext.PushProperty("LogType", "Response"))
            {
                _logger.Information(
                    "<<< RESPONSE: {Method} {Path} | Status: {StatusCode} | {Duration}ms | Client: {ClientIP}",
                    method, path, statusCode, duration, clientIp);
            }
        }

        public static void LogException(Exception ex, string method, string path, string clientIp)
        {
            using (LogContext.PushProperty("LogType", "Exception"))
            {
                _logger.Error(
                    ex,
                    "!!! EXCEPTION: {Method} {Path} | Client: {ClientIP}",
                    method, path, clientIp);
            }
        }

        public static void LogInfo(string message)
        {
            using (LogContext.PushProperty("LogType", "Info"))
            {
                _logger.Information(message);
            }
        }
    }
}
