using Google.Apis.Util;
using System;

namespace Google.Apis.Logging
{
    /// <summary>
    /// A logger than logs to StdError or StdOut.
    /// </summary>
    public sealed class ConsoleLogger : BaseLogger, ILogger
    {
        /// <summary>
        /// <c>false</c> to log to StdError; <c>true</c> to log to StdOut.
        /// </summary>
        public bool LogToStdOut
        {
            get;
        }

        /// <summary>
        /// Construct a <see cref="T:Google.Apis.Logging.ConsoleLogger" />. 
        /// </summary>
        /// <param name="minimumLogLevel">Logging will be enabled at this level and all higher levels.</param>
        /// <param name="logToStdOut"><c>true</c> to log to StdOut, defaults to logging to StdError.</param>
        /// <param name="clock">Optional <see cref="T:Google.Apis.Util.IClock" />; will use the system clock if <c>null</c>.</param>
        public ConsoleLogger(LogLevel minimumLogLevel, bool logToStdOut = false, IClock clock = null)
            : this(minimumLogLevel, logToStdOut, clock, null)
        {
        }

        private ConsoleLogger(LogLevel minimumLogLevel, bool logToStdOut, IClock clock, Type forType)
            : base(minimumLogLevel, clock, forType)
        {
            LogToStdOut = logToStdOut;
        }

        /// <inheritdoc />
        protected override ILogger BuildNewLogger(Type type)
        {
            return new ConsoleLogger(base.MinimumLogLevel, LogToStdOut, base.Clock, type);
        }

        /// <inheritdoc />
        protected override void Log(LogLevel logLevel, string formattedMessage)
        {
            (LogToStdOut ? Console.Out : Console.Error).WriteLine(formattedMessage);
        }
    }
}
