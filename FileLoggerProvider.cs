using System;
using System.IO;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace NotificationsAndQualityCheckApp.MinimalLogger
{
    internal sealed class FileLoggerProvider : ILoggerProvider
    {
        private readonly object _lock = new();
        private readonly FileLoggerOptions _options;

        public FileLoggerProvider(IOptions<FileLoggerOptions> options)
        {
            _options = options.Value ?? new FileLoggerOptions();
            if (string.IsNullOrWhiteSpace(_options.LogDirectory))
            {
                _options.LogDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "logs"));
            }

            Directory.CreateDirectory(_options.LogDirectory);
            CleanupOldFiles();
        }

        public ILogger CreateLogger(string categoryName) => new FileLogger(categoryName, this);

        public void Dispose()
        {
            // nothing to dispose
        }

        internal FileLoggerOptions Options => _options;

        internal void WriteLine(string line)
        {
            var path = GetLogPath();
            lock (_lock)
            {
                File.AppendAllText(path, line + Environment.NewLine);
            }
        }

        private string GetLogPath()
        {
            var fileName = $"logs-{DateTime.UtcNow:yyyy-MM-dd}.txt";
            return Path.Combine(_options.LogDirectory, fileName);
        }

        private void CleanupOldFiles()
        {
            try
            {
                var threshold = DateTime.UtcNow.AddDays(-_options.RetentionDays);
                foreach (var file in Directory.GetFiles(_options.LogDirectory, "logs-*.txt"))
                {
                    var info = new FileInfo(file);
                    if (info.LastWriteTimeUtc < threshold)
                    {
                        info.Delete();
                    }
                }
            }
            catch
            {
                // ignore cleanup errors to avoid breaking startup
            }
        }
    }
}
