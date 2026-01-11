using System;
using System.IO;
using Microsoft.Extensions.Logging;

namespace NotificationsAndQualityCheckApp.MinimalLogger
{
    /// <summary>
    /// Options for the minimal file logger.
    /// </summary>
    public class FileLoggerOptions
    {
        /// <summary>
        /// Directory where log files are written. Defaults to solution-root / logs.
        /// </summary>
        public string LogDirectory { get; set; } = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "logs"));

        /// <summary>
        /// Number of days to keep log files before deletion.
        /// </summary>
        public int RetentionDays { get; set; } = 30;

        /// <summary>
        /// Minimum level that will be written to the file.
        /// </summary>
        public LogLevel MinimumLevel { get; set; } = LogLevel.Information;
    }
}
