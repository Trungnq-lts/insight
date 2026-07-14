using System;

namespace Google.Apis.Http
{
    /// <summary>
    /// Indicates if exponential back-off is used automatically on exceptions in a service requests and \ or when 503 
    /// responses is returned form the server.
    /// </summary>
    [Flags]
    public enum ExponentialBackOffPolicy
    {
        /// <summary>Exponential back-off is disabled.</summary>
        None = 0x0,
        /// <summary>Exponential back-off is enabled only for exceptions.</summary>
        Exception = 0x1,
        /// <summary>Exponential back-off is enabled only for 503 HTTP Status code.</summary>
        UnsuccessfulResponse503 = 0x2
    }
}
