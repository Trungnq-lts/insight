using System;

namespace Google.Apis.Util
{
    /// <summary>
    /// A default clock implementation that wraps the <see cref="P:System.DateTime.UtcNow" />
    /// and <see cref="P:System.DateTime.Now" /> properties.
    /// </summary>
    public class SystemClock : IClock
    {
        /// <summary>The default instance.</summary>
        public static readonly IClock Default = new SystemClock();

        /// <inheritdoc />
        public DateTime Now => DateTime.Now;

        /// <inheritdoc />
        public DateTime UtcNow => DateTime.UtcNow;

        /// <summary>Constructs a new system clock.</summary>
        protected SystemClock()
        {
        }
    }
}
