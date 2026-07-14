using System.Net.Http;

namespace Google.Apis.Http
{
    /// <summary>
    /// Configurable HTTP client inherits from <see cref="T:System.Net.Http.HttpClient" /> and contains a reference to 
    /// <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" />.
    /// </summary>
    public class ConfigurableHttpClient : HttpClient
    {
        /// <summary>Gets the configurable message handler.</summary>
        public ConfigurableMessageHandler MessageHandler
        {
            get;
            private set;
        }

        /// <summary>Constructs a new HTTP client.</summary>
        public ConfigurableHttpClient(ConfigurableMessageHandler handler)
            : base(handler)
        {
            MessageHandler = handler;
            base.DefaultRequestHeaders.ExpectContinue = false;
        }
    }
}
