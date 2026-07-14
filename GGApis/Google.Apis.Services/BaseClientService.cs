using Google.Apis.Discovery;
using Google.Apis.Http;
using Google.Apis.Json;
using Google.Apis.Logging;
using Google.Apis.Requests;
using Google.Apis.Testing;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Google.Apis.Services
{
    /// <summary>
    /// A base class for a client service which provides common mechanism for all services, like 
    /// serialization and GZip support.  It should be safe to use a single service instance to make server requests
    /// concurrently from multiple threads. 
    /// This class adds a special <see cref="T:Google.Apis.Http.IHttpExecuteInterceptor" /> to the 
    /// <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" /> execute interceptor list, which uses the given 
    /// Authenticator. It calls to its applying authentication method, and injects the "Authorization" header in the 
    /// request.
    /// If the given Authenticator implements <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />, this 
    /// class adds the Authenticator to the <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" />'s unsuccessful 
    /// response handler list.
    /// </summary>
    public abstract class BaseClientService : IClientService, IDisposable
    {
        /// <summary>An initializer class for the client service.</summary>
        public class Initializer
        {
            private const string InvalidApplicationNameCharacters = "\"(),:;<=>?@[\\]{}";

            /// <summary>
            /// Gets or sets the factory for creating <see cref="T:System.Net.Http.HttpClient" /> instance. If this 
            /// property is not set the service uses a new <see cref="T:Google.Apis.Http.HttpClientFactory" /> instance.
            /// </summary>
            public IHttpClientFactory HttpClientFactory
            {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets a HTTP client initializer which is able to customize properties on 
            /// <see cref="T:Google.Apis.Http.ConfigurableHttpClient" /> and 
            /// <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" />.
            /// </summary>
            public IConfigurableHttpClientInitializer HttpClientInitializer
            {
                get;
                set;
            }

            /// <summary>
            /// Get or sets the exponential back-off policy used by the service. Default value is 
            /// <c>UnsuccessfulResponse503</c>, which means that exponential back-off is used on 503 abnormal HTTP
            /// response.
            /// If the value is set to <c>None</c>, no exponential back-off policy is used, and it's up to the user to
            /// configure the <see cref="T:Google.Apis.Http.ConfigurableMessageHandler" /> in an
            /// <see cref="T:Google.Apis.Http.IConfigurableHttpClientInitializer" /> to set a specific back-off
            /// implementation (using <see cref="T:Google.Apis.Http.BackOffHandler" />).
            /// </summary>
            public ExponentialBackOffPolicy DefaultExponentialBackOffPolicy
            {
                get;
                set;
            }

            /// <summary>Gets or sets whether this service supports GZip. Default value is <c>true</c>.</summary>
            public bool GZipEnabled
            {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the serializer. Default value is <see cref="T:Google.Apis.Json.NewtonsoftJsonSerializer" />.
            /// </summary>
            public ISerializer Serializer
            {
                get;
                set;
            }

            /// <summary>Gets or sets the API Key. Default value is <c>null</c>.</summary>
            public string ApiKey
            {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets Application name to be used in the User-Agent header. Default value is <c>null</c>. 
            /// </summary>
            public string ApplicationName
            {
                get;
                set;
            }

            /// <summary>
            /// Maximum allowed length of a URL string for GET requests. Default value is <c>2048</c>. If the value is
            /// set to <c>0</c>, requests will never be modified due to URL string length.
            /// </summary>
            public uint MaxUrlLength
            {
                get;
                set;
            }

            /// <summary>
            /// Gets or sets the base URI to use for the service. If the value is <c>null</c>,
            /// the default base URI for the service is used.
            /// </summary>
            public string BaseUri
            {
                get;
                set;
            }

            /// <summary>
            /// Builder for the x-goog-api-client header, collecting version information.
            /// Services automatically add the API library version to this.
            /// Most users will never need to configure this, but higher level abstraction Google libraries
            /// may add their own version here.
            /// </summary>
            public VersionHeaderBuilder VersionHeaderBuilder
            {
                get;
            }

            /// <summary>Constructs a new initializer with default values.</summary>
            public Initializer()
            {
                GZipEnabled = true;
                Serializer = new NewtonsoftJsonSerializer();
                DefaultExponentialBackOffPolicy = ExponentialBackOffPolicy.UnsuccessfulResponse503;
                MaxUrlLength = 2048u;
                VersionHeaderBuilder = new VersionHeaderBuilder().AppendDotNetEnvironment();
            }

            internal void Validate()
            {
                if (ApplicationName != null && ApplicationName.Any((char c) => "\"(),:;<=>?@[\\]{}".Contains(c)))
                {
                    throw new ArgumentException("Invalid Application name", "ApplicationName");
                }
            }
        }

        /// <summary>The class logger.</summary>
        private static readonly ILogger Logger = ApplicationContext.Logger.ForType<BaseClientService>();

        /// <summary>The default maximum allowed length of a URL string for GET requests.</summary>
        [VisibleForTestOnly]
        public const uint DefaultMaxUrlLength = 2048u;

        /// <summary>
        /// The BaseUri provided in the initializer, which may be null.
        /// </summary>
        protected string BaseUriOverride
        {
            get;
        }

        /// <inheritdoc />
        public ConfigurableHttpClient HttpClient
        {
            get;
            private set;
        }

        /// <inheritdoc />
        public IConfigurableHttpClientInitializer HttpClientInitializer
        {
            get;
            private set;
        }

        /// <inheritdoc />
        public bool GZipEnabled
        {
            get;
            private set;
        }

        /// <inheritdoc />
        public string ApiKey
        {
            get;
            private set;
        }

        /// <inheritdoc />
        public string ApplicationName
        {
            get;
            private set;
        }

        /// <inheritdoc />
        public ISerializer Serializer
        {
            get;
            private set;
        }

        /// <inheritdoc />
        public abstract string Name
        {
            get;
        }

        /// <inheritdoc />
        public abstract string BaseUri
        {
            get;
        }

        /// <inheritdoc />
        public abstract string BasePath
        {
            get;
        }

        /// <summary>The URI used for batch operations.</summary>
        public virtual string BatchUri => null;

        /// <summary>The path used for batch operations.</summary>
        public virtual string BatchPath => null;

        /// <inheritdoc />
        public abstract IList<string> Features
        {
            get;
        }

        /// <summary>Constructs a new base client with the specified initializer.</summary>
        protected BaseClientService(Initializer initializer)
        {
            initializer.Validate();
            string versionHeader = initializer.VersionHeaderBuilder.Clone().AppendAssemblyVersion("gdcl", GetType()).ToString();
            GZipEnabled = initializer.GZipEnabled;
            Serializer = initializer.Serializer;
            ApiKey = initializer.ApiKey;
            ApplicationName = initializer.ApplicationName;
            BaseUriOverride = initializer.BaseUri;
            if (ApplicationName == null)
            {
                Logger.Warning("Application name is not set. Please set Initializer.ApplicationName property");
            }
            HttpClientInitializer = initializer.HttpClientInitializer;
            HttpClient = CreateHttpClient(initializer, versionHeader);
        }

        /// <summary>Returns <c>true</c> if this service contains the specified feature.</summary>
        private bool HasFeature(Features feature)
        {
            return Features.Contains(Utilities.GetEnumStringValue(feature));
        }

        private ConfigurableHttpClient CreateHttpClient(Initializer initializer, string versionHeader)
        {
            IHttpClientFactory obj = initializer.HttpClientFactory ?? new HttpClientFactory();
            CreateHttpClientArgs args = new CreateHttpClientArgs
            {
                GZipEnabled = GZipEnabled,
                ApplicationName = ApplicationName,
                GoogleApiClientHeader = versionHeader
            };
            if (HttpClientInitializer != null)
            {
                args.Initializers.Add(HttpClientInitializer);
            }
            if (initializer.DefaultExponentialBackOffPolicy != 0)
            {
                args.Initializers.Add(new ExponentialBackOffInitializer(initializer.DefaultExponentialBackOffPolicy, CreateBackOffHandler));
            }
            ConfigurableHttpClient httpClient = obj.CreateHttpClient(args);
            if (initializer.MaxUrlLength != 0)
            {
                httpClient.MessageHandler.AddExecuteInterceptor(new MaxUrlLengthInterceptor(initializer.MaxUrlLength));
            }
            return httpClient;
        }

        /// <summary>
        /// Creates the back-off handler with <see cref="T:Google.Apis.Util.ExponentialBackOff" />. 
        /// Overrides this method to change the default behavior of back-off handler (e.g. you can change the maximum
        /// waited request's time span, or create a back-off handler with you own implementation of 
        /// <see cref="T:Google.Apis.Util.IBackOff" />).
        /// </summary>
        protected virtual BackOffHandler CreateBackOffHandler()
        {
            return new BackOffHandler(new ExponentialBackOff());
        }

        /// <inheritdoc />
        public void SetRequestSerailizedContent(HttpRequestMessage request, object body)
        {
            request.SetRequestSerailizedContent(this, body, GZipEnabled);
        }

        /// <inheritdoc />
        public virtual string SerializeObject(object obj)
        {
            return Serializer.Serialize(obj);
        }

        /// <inheritdoc />
        public virtual async Task<T> DeserializeResponse<T>(HttpResponseMessage response)
        {
            string text = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
            if (object.Equals(typeof(T), typeof(string)))
            {
                return (T)(object)text;
            }
            if (HasFeature(Google.Apis.Discovery.Features.LegacyDataResponse))
            {
                StandardResponse<T> sr;
                try
                {
                    sr = Serializer.Deserialize<StandardResponse<T>>(text);
                }
                catch (JsonReaderException ex2)
                {
                    throw new GoogleApiException(Name, "Failed to parse response from server as json [" + text + "]", ex2);
                }
                if (sr.Error != null)
                {
                    throw new GoogleApiException(Name, "Server error - " + sr.Error?.ToString())
                    {
                        Error = sr.Error
                    };
                }
                if (sr.Data == null)
                {
                    throw new GoogleApiException(Name, "The response could not be deserialized.");
                }
                return sr.Data;
            }
            T result;
            try
            {
                result = Serializer.Deserialize<T>(text);
            }
            catch (JsonReaderException ex)
            {
                throw new GoogleApiException(Name, "Failed to parse response from server as json [" + text + "]", ex);
            }
            string eTag = (response.Headers.ETag != null) ? response.Headers.ETag.Tag : null;
            if (result is IDirectResponseSchema && eTag != null)
            {
                (result as IDirectResponseSchema).ETag = eTag;
            }
            return result;
        }

        /// <inheritdoc />
        public virtual async Task<RequestError> DeserializeError(HttpResponseMessage response)
        {
            if (response?.Content == null)
            {
                throw new GoogleApiException(Name, "response or response content unexpectedly null.");
            }
            string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
            RequestError error;
            try
            {
                error = Serializer.Deserialize<StandardResponse<object>>(responseText)?.Error;
            }
            catch (JsonException ex)
            {
                throw new GoogleApiException(Name, responseText, ex)
                {
                    HttpStatusCode = response.StatusCode
                };
            }
            if (error == null)
            {
                throw new GoogleApiException(Name, "Error response is null")
                {
                    HttpStatusCode = response.StatusCode
                };
            }
            return error;
        }

        /// <inheritdoc />
        public virtual void Dispose()
        {
            if (HttpClient != null)
            {
                HttpClient.Dispose();
            }
        }
    }
}
