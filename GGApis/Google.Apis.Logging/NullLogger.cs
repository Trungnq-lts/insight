using System;

namespace Google.Apis.Logging
{
    /// <summary>
    /// Represents a NullLogger which does not do any logging.
    /// </summary>
    public class NullLogger : ILogger
    {
        /// <inheritdoc />
        public bool IsDebugEnabled => false;

        /// <inheritdoc />
        public ILogger ForType(Type type)
        {
            return new NullLogger();
        }

        /// <inheritdoc />
        public ILogger ForType<T>()
        {
            return new NullLogger();
        }

        /// <inheritdoc />
        public void Info(string message, params object[] formatArgs)
        {
        }

        /// <inheritdoc />
        public void Warning(string message, params object[] formatArgs)
        {
        }

        /// <inheritdoc />
        public void Debug(string message, params object[] formatArgs)
        {
        }

        /// <inheritdoc />
        public void Error(Exception exception, string message, params object[] formatArgs)
        {
        }

        /// <inheritdoc />
        public void Error(string message, params object[] formatArgs)
        {
        }
    }
}
