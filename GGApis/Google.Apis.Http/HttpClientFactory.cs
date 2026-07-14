using Google.Apis.Logging;
using System.Net;
using System.Net.Http;

namespace Google.Apis.Http
{
    /// <summary>The default implementation of the HTTP client factory.</summary>
    public class HttpClientFactory : IHttpClientFactory
    {
        /// <summary>The class logger.</summary>
        private static readonly ILogger Logger = ApplicationContext.Logger.ForType<HttpClientFactory>();

        /// <inheritdoc />
        public ConfigurableHttpClient CreateHttpClient(CreateHttpClientArgs args)
        {
            ConfigurableHttpClient client = new ConfigurableHttpClient(new ConfigurableMessageHandler(CreateHandler(args))
            {
                ApplicationName = args.ApplicationName,
                GoogleApiClientHeader = args.GoogleApiClientHeader
            });
            foreach (IConfigurableHttpClientInitializer initializer in args.Initializers)
            {
                initializer.Initialize(client);
            }
            return client;
        }

        /// <summary>Creates a HTTP message handler. Override this method to mock a message handler.</summary>
        protected virtual HttpMessageHandler CreateHandler(CreateHttpClientArgs args)
        {
            HttpClientHandler clientHandler = CreateAndConfigureClientHandler();
            if (!args.GZipEnabled)
            {
                return new StreamInterceptionHandler(clientHandler);
            }
            if (!clientHandler.SupportsAutomaticDecompression)
            {
                return new GzipDeflateHandler(new StreamInterceptionHandler(clientHandler));
            }
            clientHandler.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
            return new TwoWayDelegatingHandler(clientHandler, new GzipDeflateHandler(new StreamInterceptionHandler(CreateAndConfigureClientHandler())), (HttpRequestMessage request) => StreamInterceptionHandler.GetInterceptorProvider(request) != null);
        }

        /// <summary>
        /// Creates a simple client handler with redirection and compression disabled.
        /// </summary>
        private HttpClientHandler CreateAndConfigureClientHandler()
        {
            HttpClientHandler handler = CreateClientHandler();
            if (handler.SupportsRedirectConfiguration)
            {
                handler.AllowAutoRedirect = false;
            }
            if (handler.SupportsAutomaticDecompression)
            {
                handler.AutomaticDecompression = DecompressionMethods.None;
            }
            return handler;
        }

        /// <summary>
        /// Create a <see cref="T:System.Net.Http.HttpClientHandler" /> for use when communicating with the server.
        /// Please read the remarks closely before overriding this method.
        /// </summary>
        /// <remarks>
        /// When overriding this method, please observe the following:
        /// <list type="bullet">
        /// <item><description>
        /// <see cref="P:System.Net.Http.HttpClientHandler.AllowAutoRedirect" /> and
        /// <see cref="P:System.Net.Http.HttpClientHandler.AutomaticDecompression" />
        /// of the returned instance are configured after this method returns.
        /// Configuring these within this method will have no effect.
        /// </description></item>
        /// <item><description>
        /// Return a new instance of an <see cref="T:System.Net.Http.HttpClientHandler" /> for each call to this method.
        /// </description></item>
        /// <item><description>
        /// This method may be called once, or more than once, when initializing a single client service.
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <returns>A suitable <see cref="T:System.Net.Http.HttpClientHandler" />.</returns>
        protected virtual HttpClientHandler CreateClientHandler()
        {
            return new HttpClientHandler();
        }
    }
}
