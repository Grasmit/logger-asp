using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace NotificationsAndQualityCheckApp.MinimalLogger
{
    public static class LoggingBuilderExtensions
    {
        /// <summary>
        /// Adds the minimal file logger writing to logs-YYYY-MM-DD.txt with retention cleanup.
        /// </summary>
        public static ILoggingBuilder AddSimpleFileLogger(this ILoggingBuilder builder, Action<FileLoggerOptions>? configure = null)
        {
            if (configure != null)
            {
                builder.Services.Configure(configure);
            }
            else
            {
                builder.Services.Configure<FileLoggerOptions>(_ => { });
            }

            builder.Services.AddSingleton<ILoggerProvider, FileLoggerProvider>();
            return builder;
        }
    }
}
