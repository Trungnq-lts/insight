using Google.Apis.Util;
using System;
using System.Globalization;

namespace Google.Apis.Logging
{
    /// <summary>
    /// An abstract base logger, upon which real loggers may be built.
    /// </summary>
    public abstract class BaseLogger : ILogger
    {
        private const string DateTimeFormatString = "yyyy-MM-dd HH:mm:ss.ffffff";

        private readonly string _loggerForTypeString;

        /// <summary>
        /// The <see cref="T:Google.Apis.Util.IClock" /> being used to timestamp log entries. 
        /// </summary>
        public IClock Clock
        {
            get;
        }

        /// <summary>
        /// The type from which entries are being logged. May be <c>null</c>.
        /// </summary>
        public Type LoggerForType
        {
            get;
        }

        /// <summary>
        /// Logging is enabled at this level and all higher levels.
        /// </summary>
        public LogLevel MinimumLogLevel
        {
            get;
        }

        /// <summary>
        /// Is Debug level logging enabled?
        /// </summary>
        public bool IsDebugEnabled
        {
            get;
        }

        /// <summary>
        /// Is info level logging enabled?
        /// </summary>
        public bool IsInfoEnabled
        {
            get;
        }

        /// <summary>
        /// Is warning level logging enabled?
        /// </summary>
        public bool IsWarningEnabled
        {
            get;
        }

        /// <summary>
        /// Is error level logging enabled?
        /// </summary>
        public bool IsErrorEnabled
        {
            get;
        }

        /// <summary>
        /// Construct a <see cref="T:Google.Apis.Logging.BaseLogger" />. 
        /// </summary>
        /// <param name="minimumLogLevel">Logging will be enabled at this level and all higher levels.</param>
        /// <param name="clock">The <see cref="T:Google.Apis.Util.IClock" /> to use to timestamp log entries.</param>
        /// <param name="forType">The type from which entries are being logged. May be <c>null</c>.</param>
        protected BaseLogger(LogLevel minimumLogLevel, IClock clock, Type forType)
        {
            MinimumLogLevel = minimumLogLevel;
            IsDebugEnabled = (minimumLogLevel <= LogLevel.Debug);
            IsInfoEnabled = (minimumLogLevel <= LogLevel.Info);
            IsWarningEnabled = (minimumLogLevel <= LogLevel.Warning);
            IsErrorEnabled = (minimumLogLevel <= LogLevel.Error);
            Clock = (clock ?? SystemClock.Default);
            LoggerForType = forType;
            if (forType != null)
            {
                string namespaceStr = forType.Namespace ?? "";
                if (namespaceStr.Length > 0)
                {
                    namespaceStr += ".";
                }
                _loggerForTypeString = namespaceStr + forType.Name + " ";
            }
            else
            {
                _loggerForTypeString = "";
            }
        }

        /// <summary>
        /// Build a new logger of the derived concrete type, for use to log from the specified type.
        /// </summary>
        /// <param name="type">The type from which entries are being logged.</param>
        /// <returns>A new <see cref="T:Google.Apis.Logging.ILogger" /> instance, logging from the specified type.</returns>
        protected abstract ILogger BuildNewLogger(Type type);

        /// <inheritdoc />
        public ILogger ForType<T>()
        {
            return ForType(typeof(T));
        }

        /// <inheritdoc />
        public ILogger ForType(Type type)
        {
            if (!(type == LoggerForType))
            {
                return BuildNewLogger(type);
            }
            return this;
        }

        /// <summary>
        /// Perform the actual logging.
        /// </summary>
        /// <param name="logLevel">The <see cref="T:Google.Apis.Logging.LogLevel" /> of this log entry.</param>
        /// <param name="formattedMessage">The fully formatted log message, ready for logging.</param>
        protected abstract void Log(LogLevel logLevel, string formattedMessage);

        private string FormatLogEntry(string severityString, string message, params object[] formatArgs)
        {
            string msg = string.Format(message, formatArgs);
            string when = Clock.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.ffffff", CultureInfo.InvariantCulture);
            return severityString + when + " " + _loggerForTypeString + msg;
        }

        /// <inheritdoc />
        public void Debug(string message, params object[] formatArgs)
        {
            if (IsDebugEnabled)
            {
                Log(LogLevel.Debug, FormatLogEntry("D", message, formatArgs));
            }
        }

        /// <inheritdoc />
        public void Info(string message, params object[] formatArgs)
        {
            if (IsInfoEnabled)
            {
                Log(LogLevel.Info, FormatLogEntry("I", message, formatArgs));
            }
        }

        /// <inheritdoc />
        public void Warning(string message, params object[] formatArgs)
        {
            if (IsWarningEnabled)
            {
                Log(LogLevel.Warning, FormatLogEntry("W", message, formatArgs));
            }
        }

        /// <inheritdoc />
        public void Error(Exception exception, string message, params object[] formatArgs)
        {
            if (IsErrorEnabled)
            {
                Log(LogLevel.Error, string.Format("{0} {1}", FormatLogEntry("E", message, formatArgs), exception));
            }
        }

        /// <inheritdoc />
        public void Error(string message, params object[] formatArgs)
        {
            if (IsErrorEnabled)
            {
                Log(LogLevel.Error, FormatLogEntry("E", message, formatArgs));
            }
        }
    }
}
