using Google.Apis.Http;
using Google.Apis.Services;
using Google.Apis.Testing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Requests
{
    /// <summary>
    /// A batch request which represents individual requests to Google servers. You should add a single service 
    /// request using the <see cref="M:Google.Apis.Requests.BatchRequest.Queue``1(Google.Apis.Requests.IClientServiceRequest,Google.Apis.Requests.BatchRequest.OnResponse{``0})" /> method and execute all individual requests using 
    /// <see cref="M:Google.Apis.Requests.BatchRequest.ExecuteAsync" />. More information about the batch protocol is available in 
    /// https://developers.google.com/storage/docs/json_api/v1/how-tos/batch.
    /// <remarks>
    /// Current implementation doesn't retry on unsuccessful individual response and doesn't support requests with 
    /// different access tokens (different users or scopes).
    /// </remarks>
    /// </summary>
    public sealed class BatchRequest
    {
        /// <summary>A concrete type callback for an individual response.</summary>
        /// <typeparam name="TResponse">The response type.</typeparam>
        /// <param name="content">The content response or <c>null</c> if the request failed.</param>
        /// <param name="error">Error or <c>null</c> if the request succeeded.</param>
        /// <param name="index">The request index.</param>
        /// <param name="message">The HTTP individual response.</param>
        public delegate void OnResponse<in TResponse>(TResponse content, RequestError error, int index, HttpResponseMessage message) where TResponse : class;

        /// <summary>This inner class represents an individual inner request.</summary>
        private class InnerRequest
        {
            /// <summary>Gets or sets the client service request.</summary>
            public IClientServiceRequest ClientRequest
            {
                get;
                set;
            }

            /// <summary>Gets or sets the response class type.</summary>
            public Type ResponseType
            {
                get;
                set;
            }

            /// <summary>A callback method which will be called after an individual response was parsed.</summary>
            /// <param name="content">The content response or <c>null</c> if the request failed.</param>
            /// <param name="error">Error or <c>null</c> if the request succeeded.</param>
            /// <param name="index">The request index.</param>
            /// <param name="message">The HTTP individual response.</param>
            public virtual void OnResponse(object content, RequestError error, int index, HttpResponseMessage message)
            {
                string eTagValue = (message.Headers.ETag != null) ? message.Headers.ETag.Tag : null;
                IDirectResponseSchema eTagContainer = content as IDirectResponseSchema;
                if (eTagContainer != null && eTagContainer.ETag == null && eTagValue != null)
                {
                    eTagContainer.ETag = eTagValue;
                }
            }
        }

        /// <summary>
        /// This generic inner class represents an individual inner request with a generic response type.
        /// </summary>
        private class InnerRequest<TResponse> : InnerRequest where TResponse : class
        {
            /// <summary>Gets or sets a concrete type callback for an individual response. </summary>
            public OnResponse<TResponse> OnResponseCallback
            {
                get;
                set;
            }

            public override void OnResponse(object content, RequestError error, int index, HttpResponseMessage message)
            {
                base.OnResponse(content, error, index, message);
                if (OnResponseCallback != null)
                {
                    OnResponseCallback(content as TResponse, error, index, message);
                }
            }
        }

        private const string DefaultBatchUrl = "https://www.googleapis.com/batch";

        private const int QueueLimit = 1000;

        private readonly IList<InnerRequest> allRequests = new List<InnerRequest>();

        private readonly string batchUrl;

        private readonly IClientService service;

        internal string BatchUrl => batchUrl;

        /// <summary>Gets the count of all queued requests.</summary>
        public int Count => allRequests.Count;

        /// <summary>
        /// Constructs a new batch request using the given service. See 
        /// <see cref="M:Google.Apis.Requests.BatchRequest.#ctor(Google.Apis.Services.IClientService,System.String)" /> for more information.
        /// </summary>
        public BatchRequest(IClientService service)
            : this(service, (service as BaseClientService)?.BatchUri ?? "https://www.googleapis.com/batch")
        {
        }

        /// <summary>
        /// Constructs a new batch request using the given service. The service's HTTP client is used to create a 
        /// request to the given server URL and its serializer members are used to serialize the request and 
        /// deserialize the response.
        /// </summary>
        public BatchRequest(IClientService service, string batchUrl)
        {
            this.batchUrl = batchUrl;
            this.service = service;
        }

        /// <summary>Queues an individual request.</summary>
        /// <typeparam name="TResponse">The response's type.</typeparam>
        /// <param name="request">The individual request.</param>
        /// <param name="callback">A callback which will be called after a response was parsed.</param>
        public void Queue<TResponse>(IClientServiceRequest request, OnResponse<TResponse> callback) where TResponse : class
        {
            if (Count > 1000)
            {
                throw new InvalidOperationException("A batch request cannot contain more than 1000 single requests");
            }
            allRequests.Add(new InnerRequest<TResponse>
            {
                ClientRequest = request,
                ResponseType = typeof(TResponse),
                OnResponseCallback = callback
            });
        }

        /// <summary>Asynchronously executes the batch request.</summary>
        public Task ExecuteAsync()
        {
            return ExecuteAsync(CancellationToken.None);
        }

        /// <summary>Asynchronously executes the batch request.</summary>
        /// <param name="cancellationToken">Cancellation token to cancel operation.</param>
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            if (Count < 1)
            {
                return;
            }
            ConfigurableHttpClient httpClient = service.HttpClient;
            HttpContent outerContent = await CreateOuterRequestContent(allRequests.Select((InnerRequest r) => r.ClientRequest)).ConfigureAwait(continueOnCapturedContext: false);
            HttpResponseMessage result = await httpClient.PostAsync(new Uri(batchUrl), outerContent, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
            result.EnsureSuccessStatusCode();
            string fullContent2 = await result.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
            string contentType = result.Content.Headers.GetValues("Content-Type").First();
            string boundary = contentType.Substring(contentType.IndexOf("boundary=") + "boundary=".Length);
            int requestIndex = 0;
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                int startIndex = fullContent2.IndexOf("--" + boundary);
                if (startIndex != -1)
                {
                    fullContent2 = fullContent2.Substring(startIndex + boundary.Length + 2);
                    int endIndex = fullContent2.IndexOf("--" + boundary);
                    if (endIndex != -1)
                    {
                        HttpResponseMessage responseMessage = ParseAsHttpResponse(fullContent2.Substring(0, endIndex));
                        if (responseMessage.IsSuccessStatusCode)
                        {
                            string responseContent = await responseMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
                            object content = service.Serializer.Deserialize(responseContent, allRequests[requestIndex].ResponseType);
                            allRequests[requestIndex].OnResponse(content, null, requestIndex, responseMessage);
                        }
                        else
                        {
                            RequestError error = await service.DeserializeError(responseMessage).ConfigureAwait(continueOnCapturedContext: false);
                            allRequests[requestIndex].OnResponse(null, error, requestIndex, responseMessage);
                        }
                        requestIndex++;
                        fullContent2 = fullContent2.Substring(endIndex);
                        continue;
                    }
                    break;
                }
                break;
            }
        }

        /// <summary>Parses the given string content to a HTTP response.</summary>
        [VisibleForTestOnly]
        internal static HttpResponseMessage ParseAsHttpResponse(string content)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            using (StringReader reader = new StringReader(content))
            {
                string line3 = reader.ReadLine();
                while (string.IsNullOrEmpty(line3))
                {
                    line3 = reader.ReadLine();
                }
                while (!string.IsNullOrEmpty(line3))
                {
                    line3 = reader.ReadLine();
                }
                line3 = reader.ReadLine();
                while (string.IsNullOrEmpty(line3))
                {
                    line3 = reader.ReadLine();
                }
                int code = (int)(response.StatusCode = (HttpStatusCode)int.Parse(line3.Split(' ')[1]));
                IDictionary<string, string> headersDic = new Dictionary<string, string>();
                while (!string.IsNullOrEmpty(line3 = reader.ReadLine()))
                {
                    int separatorIndex = line3.IndexOf(':');
                    string key = line3.Substring(0, separatorIndex).Trim();
                    string value = line3.Substring(separatorIndex + 1).Trim();
                    if (headersDic.ContainsKey(key))
                    {
                        headersDic[key] = headersDic[key] + ", " + value;
                    }
                    else
                    {
                        headersDic.Add(key, value);
                    }
                }
                string mediaType = null;
                if (headersDic.ContainsKey("Content-Type"))
                {
                    mediaType = headersDic["Content-Type"].Split(';', ' ')[0];
                    headersDic.Remove("Content-Type");
                }
                response.Content = new StringContent(reader.ReadToEnd(), Encoding.UTF8, mediaType);
                foreach (KeyValuePair<string, string> keyValue in headersDic)
                {
                    HttpHeaders headers = response.Headers;
                    if (typeof(HttpContentHeaders).GetProperty(keyValue.Key.Replace("-", "")) != null)
                    {
                        headers = response.Content.Headers;
                    }
                    if (!headers.TryAddWithoutValidation(keyValue.Key, keyValue.Value))
                    {
                        throw new FormatException($"Could not parse header {keyValue.Key} from batch reply");
                    }
                }
                return response;
            }
        }

        /// <summary>
        /// Creates the batch outer request content which includes all the individual requests to Google servers.
        /// </summary>
        [VisibleForTestOnly]
        internal static async Task<HttpContent> CreateOuterRequestContent(IEnumerable<IClientServiceRequest> requests)
        {
            MultipartContent mixedContent = new MultipartContent("mixed");
            foreach (IClientServiceRequest request in requests)
            {
                MultipartContent multipartContent = mixedContent;
                multipartContent.Add(await CreateIndividualRequest(request).ConfigureAwait(continueOnCapturedContext: false));
            }
            return mixedContent;
        }

        /// <summary>Creates the individual server request.</summary>
        [VisibleForTestOnly]
        internal static async Task<HttpContent> CreateIndividualRequest(IClientServiceRequest request)
        {
            StringContent stringContent = new StringContent(await CreateRequestContentString(request.CreateRequest(false)).ConfigureAwait(continueOnCapturedContext: false));
            stringContent.Headers.ContentType = new MediaTypeHeaderValue("application/http");
            return stringContent;
        }

        /// <summary>
        /// Creates a string representation that includes the request's headers and content based on the input HTTP 
        /// request message.
        /// </summary>
        [VisibleForTestOnly]
        internal static async Task<string> CreateRequestContentString(HttpRequestMessage requestMessage)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("{0} {1}", requestMessage.Method, requestMessage.RequestUri.AbsoluteUri);
            foreach (KeyValuePair<string, IEnumerable<string>> otherHeader in requestMessage.Headers)
            {
                sb.Append(Environment.NewLine).AppendFormat("{0}: {1}", otherHeader.Key, string.Join(", ", otherHeader.Value.ToArray()));
            }
            if (requestMessage.Content != null)
            {
                foreach (KeyValuePair<string, IEnumerable<string>> contentHeader in requestMessage.Content.Headers)
                {
                    sb.Append(Environment.NewLine).AppendFormat("{0}: {1}", contentHeader.Key, string.Join(", ", contentHeader.Value.ToArray()));
                }
            }
            if (requestMessage.Content != null)
            {
                sb.Append(Environment.NewLine);
                string content = await requestMessage.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
                sb.Append("Content-Length:  ").Append(content.Length);
                sb.Append(Environment.NewLine).Append(Environment.NewLine).Append(content);
            }
            return sb.Append(Environment.NewLine).ToString();
        }
    }
}
