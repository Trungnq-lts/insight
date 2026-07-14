using System.Collections.Generic;

namespace Google.Apis.Http
{
    /// <summary>Arguments for creating a HTTP client.</summary>
    public class CreateHttpClientArgs
    {
        /// <summary>Gets or sets whether GZip is enabled.</summary>
        public bool GZipEnabled
        {
            get;
            set;
        }

        /// <summary>Gets or sets the application name that is sent in the User-Agent header.</summary>
        public string ApplicationName
        {
            get;
            set;
        }

        /// <summary>Gets a list of initializers to initialize the HTTP client instance.</summary>
        public IList<IConfigurableHttpClientInitializer> Initializers
        {
            get;
            private set;
        }

        /// <summary>Gets or sets the value for the x-goog-api-client header</summary>
        public string GoogleApiClientHeader
        {
            get;
            set;
        }

        /// <summary>Constructs a new argument instance.</summary>
        public CreateHttpClientArgs()
        {
            Initializers = new List<IConfigurableHttpClientInitializer>();
        }
    }
}
