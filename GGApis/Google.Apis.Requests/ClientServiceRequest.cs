using Google.Apis.Discovery;
using Google.Apis.Http;
using Google.Apis.Logging;
using Google.Apis.Requests.Parameters;
using Google.Apis.Services;
using Google.Apis.Testing;
using Google.Apis.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Requests
{
    /// <summary>
    /// Represents an abstract request base class to make requests to a service.
    /// </summary>
    public abstract class ClientServiceRequest
    {
        /// <summary>Unsuccessful response handlers for this request only.</summary>
        protected List<IHttpUnsuccessfulResponseHandler> _unsuccessfulResponseHandlers;

        /// <summary>Exception handlers for this request only.</summary>
        protected List<IHttpExceptionHandler> _exceptionHandlers;

        /// <summary>Unsuccessful response handlers for this request only.</summary>
        protected List<IHttpExecuteInterceptor> _executeInterceptors;

        /// <summary>
        /// Credential to use for this request.
        /// If <see cref="P:Google.Apis.Requests.ClientServiceRequest.Credential" /> implements <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />
        /// then it will also be included as a handler of an unsuccessful response.
        /// </summary>
        public IHttpExecuteInterceptor Credential
        {
            get;
            set;
        }

        /// <summary>
        /// Add an unsuccessful response handler for this request only.
        /// </summary>
        /// <param name="handler">The unsuccessful response handler. Must not be <c>null</c>.</param>
        public void AddUnsuccessfulResponseHandler(IHttpUnsuccessfulResponseHandler handler)
        {
            handler.ThrowIfNull("handler");
            if (_unsuccessfulResponseHandlers == null)
            {
                _unsuccessfulResponseHandlers = new List<IHttpUnsuccessfulResponseHandler>();
            }
            _unsuccessfulResponseHandlers.Add(handler);
        }

        /// <summary>
        /// Add an exception handler for this request only.
        /// </summary>
        /// <param name="handler">The exception handler. Must not be <c>null</c>.</param>
        public void AddExceptionHandler(IHttpExceptionHandler handler)
        {
            handler.ThrowIfNull("handler");
            if (_exceptionHandlers == null)
            {
                _exceptionHandlers = new List<IHttpExceptionHandler>();
            }
            _exceptionHandlers.Add(handler);
        }

        /// <summary>
        /// Add an unsuccessful response handler for this request only.
        /// </summary>
        /// <param name="handler">The unsuccessful response handler. Must not be <c>null</c>.</param>
        public void AddExecuteInterceptor(IHttpExecuteInterceptor handler)
        {
            handler.ThrowIfNull("handler");
            if (_executeInterceptors == null)
            {
                _executeInterceptors = new List<IHttpExecuteInterceptor>();
            }
            _executeInterceptors.Add(handler);
        }
    }
    /// <summary>
    /// Represents an abstract, strongly typed request base class to make requests to a service.
    /// Supports a strongly typed response.
    /// </summary>
    /// <typeparam name="TResponse">The type of the response object</typeparam>
    public abstract class ClientServiceRequest<TResponse> : ClientServiceRequest, IClientServiceRequest<TResponse>, IClientServiceRequest
    {
        /// <summary>The class logger.</summary>
        private static readonly ILogger Logger = ApplicationContext.Logger.ForType<ClientServiceRequest<TResponse>>();

        /// <summary>The service on which this request will be executed.</summary>
        private readonly IClientService service;

        /// <summary>Defines whether the E-Tag will be used in a specified way or be ignored.</summary>
        public ETagAction ETagAction
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the callback for modifying HTTP requests made by this service request.
        /// </summary>
        public Action<HttpRequestMessage> ModifyRequest
        {
            get;
            set;
        }

        /// <inheritdoc />
        public abstract string MethodName
        {
            get;
        }

        /// <inheritdoc />
        public abstract string RestPath
        {
            get;
        }

        /// <inheritdoc />
        public abstract string HttpMethod
        {
            get;
        }

        /// <inheritdoc />
        public IDictionary<string, IParameter> RequestParameters
        {
            get;
            private set;
        }

        /// <inheritdoc />
        public IClientService Service => service;

        /// <summary>Creates a new service request.</summary>
        protected ClientServiceRequest(IClientService service)
        {
            this.service = service;
        }

        /// <summary>
        /// Initializes request's parameters. Inherited classes MUST override this method to add parameters to the
        /// <see cref="P:Google.Apis.Requests.ClientServiceRequest`1.RequestParameters" /> dictionary.
        /// </summary>
        protected virtual void InitParameters()
        {
            RequestParameters = new Dictionary<string, IParameter>();
        }

        /// <inheritdoc />
        public TResponse Execute()
        {
            try
            {
                using (HttpResponseMessage response = ExecuteUnparsedAsync(CancellationToken.None).Result)
                {
                    return ParseResponse(response).Result;
                }
            }
            catch (AggregateException aex)
            {
                ExceptionDispatchInfo.Capture(aex.InnerException ?? aex).Throw();
                throw;
            }
        }

        /// <inheritdoc />
        public Stream ExecuteAsStream()
        {
            try
            {
                return ExecuteUnparsedAsync(CancellationToken.None).Result.Content.ReadAsStreamAsync().Result;
            }
            catch (AggregateException ex)
            {
                throw ex.InnerException;
            }
            catch (Exception ex2)
            {
                throw ex2;
            }
        }

        /// <inheritdoc />
        public async Task<TResponse> ExecuteAsync()
        {
            return await ExecuteAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <inheritdoc />
        public async Task<TResponse> ExecuteAsync(CancellationToken cancellationToken)
        {
            using (HttpResponseMessage response = await ExecuteUnparsedAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
            {
                cancellationToken.ThrowIfCancellationRequested();
                return await ParseResponse(response).ConfigureAwait(continueOnCapturedContext: false);
            }
        }

        /// <inheritdoc />
        public async Task<Stream> ExecuteAsStreamAsync()
        {
            return await ExecuteAsStreamAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <inheritdoc />
        public async Task<Stream> ExecuteAsStreamAsync(CancellationToken cancellationToken)
        {
            HttpResponseMessage obj = await ExecuteUnparsedAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
            cancellationToken.ThrowIfCancellationRequested();
            return await obj.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <summary>Sync executes the request without parsing the result. </summary>
        private async Task<HttpResponseMessage> ExecuteUnparsedAsync(CancellationToken cancellationToken)
        {
            using (HttpRequestMessage request = CreateRequest())
            {
                return await service.HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
            }
        }

        /// <summary>Parses the response and deserialize the content into the requested response object. </summary>
        private async Task<TResponse> ParseResponse(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return await service.DeserializeResponse<TResponse>(response).ConfigureAwait(continueOnCapturedContext: false);
            }
            RequestError error = await service.DeserializeError(response).ConfigureAwait(continueOnCapturedContext: false);
            throw new GoogleApiException(service.Name, error.ToString())
            {
                Error = error,
                HttpStatusCode = response.StatusCode
            };
        }

        /// <inheritdoc />
        public HttpRequestMessage CreateRequest(bool? overrideGZipEnabled = null)
        {
            HttpRequestMessage request = CreateBuilder().CreateRequest();
            object body = GetBody();
            request.SetRequestSerailizedContent(service, body, overrideGZipEnabled.HasValue ? overrideGZipEnabled.Value : service.GZipEnabled);
            AddETag(request);
            if (_unsuccessfulResponseHandlers != null)
            {
                request.Properties.Add("__UnsuccessfulResponseHandlerKey", _unsuccessfulResponseHandlers);
            }
            if (_exceptionHandlers != null)
            {
                request.Properties.Add("__ExceptionHandlerKey", _exceptionHandlers);
            }
            if (_executeInterceptors != null)
            {
                request.Properties.Add("__ExecuteInterceptorKey", _executeInterceptors);
            }
            if (base.Credential != null)
            {
                request.Properties.Add("__CredentialKey", base.Credential);
            }
            ModifyRequest?.Invoke(request);
            return request;
        }

        /// <summary>
        /// Creates the <see cref="T:Google.Apis.Requests.RequestBuilder" /> which is used to generate a request.
        /// </summary>
        /// <returns>
        /// A new builder instance which contains the HTTP method and the right Uri with its path and query parameters.
        /// </returns>
        private RequestBuilder CreateBuilder()
        {
            RequestBuilder builder = new RequestBuilder
            {
                BaseUri = new Uri(Service.BaseUri),
                Path = RestPath,
                Method = HttpMethod
            };
            if (service.ApiKey != null)
            {
                builder.AddParameter(RequestParameterType.Query, "key", service.ApiKey);
            }
            IDictionary<string, object> parameters = ParameterUtils.CreateParameterDictionary(this);
            AddParameters(builder, ParameterCollection.FromDictionary(parameters));
            return builder;
        }

        /// <summary>Generates the right URL for this request.</summary>
        protected string GenerateRequestUri()
        {
            return CreateBuilder().BuildUri().AbsoluteUri;
        }

        /// <summary>Returns the body of this request.</summary>
        /// <returns>The body of this request.</returns>
        protected virtual object GetBody()
        {
            return null;
        }

        /// <summary>
        /// Adds the right ETag action (e.g. If-Match) header to the given HTTP request if the body contains ETag.
        /// </summary>
        private void AddETag(HttpRequestMessage request)
        {
            IDirectResponseSchema body = GetBody() as IDirectResponseSchema;
            if (body != null && !string.IsNullOrEmpty(body.ETag))
            {
                string etag = body.ETag;
                switch ((ETagAction == ETagAction.Default) ? GetDefaultETagAction(HttpMethod) : ETagAction)
                {
                    case ETagAction.IfMatch:
                        request.Headers.TryAddWithoutValidation("If-Match", etag);
                        break;
                    case ETagAction.IfNoneMatch:
                        request.Headers.TryAddWithoutValidation("If-None-Match", etag);
                        break;
                }
            }
        }

        /// <summary>Returns the default ETagAction for a specific HTTP verb.</summary>
        [VisibleForTestOnly]
        public static ETagAction GetDefaultETagAction(string httpMethod)
        {
            if (httpMethod != null)
            {
                if (httpMethod == "GET")
                {
                    return ETagAction.IfNoneMatch;
                }
                if (httpMethod == "PUT" || httpMethod == "POST" || httpMethod == "PATCH" || httpMethod == "DELETE")
                {
                    return ETagAction.IfMatch;
                }
            }
            return ETagAction.Ignore;
        }

        /// <summary>Adds path and query parameters to the given <c>requestBuilder</c>.</summary>
        private void AddParameters(RequestBuilder requestBuilder, ParameterCollection inputParameters)
        {
            foreach (KeyValuePair<string, string> parameter2 in inputParameters)
            {
                if (!RequestParameters.TryGetValue(parameter2.Key, out IParameter parameterDefinition))
                {
                    throw new GoogleApiException(Service.Name, $"Invalid parameter \"{parameter2.Key}\" was specified");
                }
                string value = parameter2.Value;
                if (!ParameterValidator.ValidateParameter(parameterDefinition, value))
                {
                    throw new GoogleApiException(Service.Name, $"Parameter validation failed for \"{parameterDefinition.Name}\"");
                }
                if (value == null)
                {
                    value = parameterDefinition.DefaultValue;
                }
                switch (parameterDefinition.ParameterType)
                {
                    case "path":
                        requestBuilder.AddParameter(RequestParameterType.Path, parameter2.Key, value);
                        break;
                    case "query":
                        if (!object.Equals(value, parameterDefinition.DefaultValue) || parameterDefinition.IsRequired)
                        {
                            requestBuilder.AddParameter(RequestParameterType.Query, parameter2.Key, value);
                        }
                        break;
                    default:
                        throw new GoogleApiException(service.Name, $"Unsupported parameter type \"{parameterDefinition.ParameterType}\" for \"{parameterDefinition.Name}\"");
                }
            }
            foreach (IParameter parameter in RequestParameters.Values)
            {
                if (parameter.IsRequired && !inputParameters.ContainsKey(parameter.Name))
                {
                    throw new GoogleApiException(service.Name, $"Parameter \"{parameter.Name}\" is missing");
                }
            }
        }
    }
}
