using GiveAid.Application.Interfaces.Logging;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Logging
{
    public class SerilogLogger<T> : IAppLogger<T>
    {
        private readonly Serilog.ILogger _logger;

        public SerilogLogger()
        {
            _logger = Log.ForContext<T>();
        }

        public void LogInformation(string message, params object[] args) => _logger.Information(message, args);
        public void LogWarning(string message, params object[] args) => _logger.Warning(message, args);
        public void LogError(Exception ex, string message = "", params object[] args) => _logger.Error(ex, message, args);
        public void LogDebug(string message, params object[] args) => _logger.Debug(message, args);
    }

}
