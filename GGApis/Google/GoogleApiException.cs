using Google.Apis.Requests;
using Google.Apis.Util;
using System;
using System.Net;

namespace Google
{
    /// <summary>Represents an exception thrown by an API Service.</summary>
    public class GoogleApiException : Exception
    {
        private readonly string serviceName;

        /// <summary>Gets the service name which related to this exception.</summary>
        public string ServiceName => serviceName;

        /// <summary>The Error which was returned from the server, or <c>null</c> if unavailable.</summary>
        public RequestError Error
        {
            get;
            set;
        }

        /// <summary>The HTTP status code which was returned along with this error, or 0 if unavailable.</summary>
        public HttpStatusCode HttpStatusCode
        {
            get;
            set;
        }

        /// <summary>Creates an API Service exception.</summary>
        public GoogleApiException(string serviceName, string message, Exception inner)
            : base(message, inner)
        {
            serviceName.ThrowIfNull("serviceName");
            this.serviceName = serviceName;
        }

        /// <summary>Creates an API Service exception.</summary>
        public GoogleApiException(string serviceName, string message)
            : this(serviceName, message, null)
        {
        }

        /// <summary>
        /// Returns a summary of this exception.
        /// </summary>
        /// <returns>A summary of this exception.</returns>
        public override string ToString()
        {
            return string.Format("The service {1} has thrown an exception: {0}", base.ToString(), serviceName);
        }
    }
}
