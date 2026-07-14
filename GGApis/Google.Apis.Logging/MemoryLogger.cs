using Google.Apis.Util;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Google.Apis.Logging
{
    /// <summary>
    /// A logger than logs to an in-memory buffer.
    /// Generally for use during tests.
    /// </summary>
    public sealed class MemoryLogger : BaseLogger, ILogger
    {
        private readonly int _maximumEntryCount;

        private readonly List<string> _logEntries;

        /// <summary>
        /// The list of log entries.
        /// </summary>
        public IList<string> LogEntries
        {
            get;
        }

        /// <summary>
        /// Construct a <see cref="T:Google.Apis.Logging.MemoryLogger" />. 
        /// </summary>
        /// <param name="minimumLogLevel">Logging will be enabled at this level and all higher levels.</param>
        /// <param name="maximumEntryCount">The maximum number of log entries. Further log entries will be silently discarded.</param>
        /// <param name="clock">Optional <see cref="T:Google.Apis.Util.IClock" />; will use the system clock if <c>null</c>.</param>
        public MemoryLogger(LogLevel minimumLogLevel, int maximumEntryCount = 1000, IClock clock = null)
            : this(minimumLogLevel, maximumEntryCount, clock, new List<string>(), null)
        {
        }

        private MemoryLogger(LogLevel minimumLogLevel, int maximumEntryCount, IClock clock, List<string> logEntries, Type forType)
            : base(minimumLogLevel, clock, forType)
        {
            _logEntries = logEntries;
            LogEntries = new ReadOnlyCollection<string>(_logEntries);
            _maximumEntryCount = maximumEntryCount;
        }

        /// <inheritdoc />
        protected override ILogger BuildNewLogger(Type type)
        {
            return new MemoryLogger(base.MinimumLogLevel, _maximumEntryCount, base.Clock, _logEntries, type);
        }

        /// <inheritdoc />
        protected override void Log(LogLevel logLevel, string formattedMessage)
        {
            lock (_logEntries)
            {
                if (_logEntries.Count < _maximumEntryCount)
                {
                    _logEntries.Add(formattedMessage);
                }
            }
        }
    }
}
