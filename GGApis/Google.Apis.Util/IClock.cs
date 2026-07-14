using System;

namespace Google.Apis.Util
{
    /// <summary>Clock wrapper for getting the current time.</summary>
    public interface IClock
    {
        /// <summary>
        /// Gets a <see cref="T:System.DateTime" /> object that is set to the current date and time on this computer, 
        /// expressed as the local time.
        /// </summary>
        [Obsolete("System local time is almost always inappropriate to use. If you really need this, call UtcNow and then call ToLocalTime on the result")]
        DateTime Now
        {
            get;
        }

        /// <summary>
        /// Gets a <see cref="T:System.DateTime" /> object that is set to the current date and time on this computer, 
        /// expressed as UTC time.
        /// </summary>
        DateTime UtcNow
        {
            get;
        }
    }
}
