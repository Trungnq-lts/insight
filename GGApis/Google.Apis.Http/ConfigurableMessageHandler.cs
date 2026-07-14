using Google.Apis.Logging;
using Google.Apis.Testing;
using Google.Apis.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Http
{
    /// <summary>
    /// A message handler which contains the main logic of our HTTP requests. It contains a list of 
    /// <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />s for handling abnormal responses, a list of 
    /// <see cref="T:Google.Apis.Http.IHttpExceptionHandler" />s for handling exception in a request and a list of 
    /// <see cref="T:Google.Apis.Http.IHttpExecuteInterceptor" />s for intercepting a request before it has been sent to the server.
    /// It also contains important properties like number of tries, follow redirect, etc.
    /// </summary>
    public class ConfigurableMessageHandler : DelegatingHandler
    {
        /// <summary>
        /// Specifies the type(s) of request/response events to log.
        /// </summary>
        [Flags]
        public enum LogEventType
        {
            /// <summary>
            /// Log no request/response information.
            /// </summary>
            None = 0x0,
            /// <summary>
            /// Log the request URI.
            /// </summary>
            RequestUri = 0x1,
            /// <summary>
            /// Log the request headers.
            /// </summary>
            RequestHeaders = 0x2,
            /// <summary>
            /// Log the request body. The body is assumed to be ASCII, and non-printable charaters are replaced by '.'.
            /// Warning: This causes the body content to be buffered in memory, so use with care for large requests.
            /// </summary>
            RequestBody = 0x4,
            /// <summary>
            /// Log the response status.
            /// </summary>
            ResponseStatus = 0x8,
            /// <summary>
            /// Log the response headers.
            /// </summary>
            ResponseHeaders = 0x10,
            /// <summary>
            /// Log the response body. The body is assumed to be ASCII, and non-printable characters are replaced by '.'.
            /// Warning: This causes the body content to be buffered in memory, so use with care for large responses.
            /// </summary>
            ResponseBody = 0x20,
            /// <summary>
            /// Log abnormal response messages.
            /// </summary>
            ResponseAbnormal = 0x40
        }

        /// <summary>The class logger.</summary>
        private static readonly ILogger Logger = ApplicationContext.Logger.ForType<ConfigurableMessageHandler>();

        /// <summary>Maximum allowed number of tries.</summary>
        [VisibleForTestOnly]
        public const int MaxAllowedNumTries = 20;

        /// <summary>
        /// Key for unsuccessful response handlers in an <see cref="T:System.Net.Http.HttpRequestMessage" /> properties.
        /// </summary>
        public const string UnsuccessfulResponseHandlerKey = "__UnsuccessfulResponseHandlerKey";

        /// <summary>
        /// Key for exception handlers in an <see cref="T:System.Net.Http.HttpRequestMessage" /> properties.
        /// </summary>
        public const string ExceptionHandlerKey = "__ExceptionHandlerKey";

        /// <summary>
        /// Key for execute handlers in an <see cref="T:System.Net.Http.HttpRequestMessage" /> properties.
        /// </summary>
        public const string ExecuteInterceptorKey = "__ExecuteInterceptorKey";

        /// <summary>
        /// Key for a stream response interceptor provider in an <see cref="T:System.Net.Http.HttpRequestMessage" /> properties.
        /// </summary>
        public const string ResponseStreamInterceptorProviderKey = "__ResponseStreamInterceptorProviderKey";

        /// <summary>
        /// Key for a credential in a <see cref="T:System.Net.Http.HttpRequestMessage" /> properties.
        /// </summary>
        public const string CredentialKey = "__CredentialKey";

        /// <summary>The current API version of this client library.</summary>
        private static readonly string ApiVersion = Utilities.GetLibraryVersion();

        /// <summary>The User-Agent suffix header which contains the <see cref="F:Google.Apis.Http.ConfigurableMessageHandler.ApiVersion" />.</summary>
        private static readonly string UserAgentSuffix = "google-api-dotnet-client/" + ApiVersion + " (gzip)";

        private readonly object unsuccessfulResponseHandlersLock = new object();

        private readonly object exceptionHandlersLock = new object();

        private readonly object executeInterceptorsLock = new object();

        /// <summary>A list of <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />.</summary>
        private readonly IList<IHttpUnsuccessfulResponseHandler> unsuccessfulResponseHandlers = new List<IHttpUnsuccessfulResponseHandler>();

        /// <summary>A list of <see cref="T:Google.Apis.Http.IHttpExceptionHandler" />.</summary>
        private readonly IList<IHttpExceptionHandler> exceptionHandlers = new List<IHttpExceptionHandler>();

        /// <summary>A list of <see cref="T:Google.Apis.Http.IHttpExecuteInterceptor" />.</summary>
        private readonly IList<IHttpExecuteInterceptor> executeInterceptors = new List<IHttpExecuteInterceptor>();

        private int _loggingRequestId;

        private ILogger _instanceLogger = Logger;

        /// <summary>Number of tries. Default is <c>3</c>.</summary>
        private int numTries = 3;

        /// <summary>Number of redirects allowed. Default is <c>10</c>.</summary>
        private int numRedirects = 10;

        /// <summary>
        /// Gets a list of <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />s.
        /// <remarks>
        /// Since version 1.10, <see cref="M:Google.Apis.Http.ConfigurableMessageHandler.AddUnsuccessfulResponseHandler(Google.Apis.Http.IHttpUnsuccessfulResponseHandler)" /> and
        /// <see cref="M:Google.Apis.Http.ConfigurableMessageHandler.RemoveUnsuccessfulResponseHandler(Google.Apis.Http.IHttpUnsuccessfulResponseHandler)" /> were added in order to keep this class thread-safe.
        /// More information is available on
        /// <a href="https://github.com/google/google-api-dotnet-client/issues/592">#592</a>.
        /// </remarks>
        /// </summary>
        [Obsolete("Use AddUnsuccessfulResponseHandler or RemoveUnsuccessfulResponseHandler instead.")]
        public IList<IHttpUnsuccessfulResponseHandler> UnsuccessfulResponseHandlers => unsuccessfulResponseHandlers;

        /// <summary>
        /// Gets a list of <see cref="T:Google.Apis.Http.IHttpExceptionHandler" />s.
        /// <remarks>
        /// Since version 1.10, <see cref="M:Google.Apis.Http.ConfigurableMessageHandler.AddExceptionHandler(Google.Apis.Http.IHttpExceptionHandler)" /> and <see cref="M:Google.Apis.Http.ConfigurableMessageHandler.RemoveExceptionHandler(Google.Apis.Http.IHttpExceptionHandler)" /> were added
        /// in order to keep this class thread-safe.  More information is available on
        /// <a href="https://github.com/google/google-api-dotnet-client/issues/592">#592</a>.
        /// </remarks>
        /// </summary>
        [Obsolete("Use AddExceptionHandler or RemoveExceptionHandler instead.")]
        public IList<IHttpExceptionHandler> ExceptionHandlers => exceptionHandlers;

        /// <summary>
        /// Gets a list of <see cref="T:Google.Apis.Http.IHttpExecuteInterceptor" />s.
        /// <remarks>
        /// Since version 1.10, <see cref="M:Google.Apis.Http.ConfigurableMessageHandler.AddExecuteInterceptor(Google.Apis.Http.IHttpExecuteInterceptor)" /> and <see cref="M:Google.Apis.Http.ConfigurableMessageHandler.RemoveExecuteInterceptor(Google.Apis.Http.IHttpExecuteInterceptor)" /> were
        /// added in order to keep this class thread-safe.  More information is available on
        /// <a href="https://github.com/google/google-api-dotnet-client/issues/592">#592</a>.
        /// </remarks>
        /// </summary>
        [Obsolete("Use AddExecuteInterceptor or RemoveExecuteInterceptor instead.")]
        public IList<IHttpExecuteInterceptor> ExecuteInterceptors => executeInterceptors;

        /// <summary>
        /// For testing only.
        /// This defaults to the static <see cref="F:Google.Apis.Http.ConfigurableMessageHandler.Logger" />, but can be overridden for fine-grain testing. 
        /// </summary>
        internal ILogger InstanceLogger
        {
            get
            {
                return _instanceLogger;
            }
            set
            {
                _instanceLogger = value.ForType<ConfigurableMessageHandler>();
            }
        }

        /// <summary>
        /// Gets or sets the number of tries that will be allowed to execute. Retries occur as a result of either
        /// <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" /> or <see cref="T:Google.Apis.Http.IHttpExceptionHandler" /> which handles the
        /// abnormal HTTP response or exception before being terminated. 
        /// Set <c>1</c> for not retrying requests. The default value is <c>3</c>.
        /// <remarks>
        /// The number of allowed redirects (3xx) is defined by <see cref="P:Google.Apis.Http.ConfigurableMessageHandler.NumRedirects" />. This property defines
        /// only the allowed tries for &gt;=400 responses, or when an exception is thrown. For example if you set 
        /// <see cref="P:Google.Apis.Http.ConfigurableMessageHandler.NumTries" /> to 1 and <see cref="P:Google.Apis.Http.ConfigurableMessageHandler.NumRedirects" /> to 5, the library will send up to five redirect
        /// requests, but will not send any retry requests due to an error HTTP status code.
        /// </remarks>
        /// </summary>
        public int NumTries
        {
            get
            {
                return numTries;
            }
            set
            {
                if (value > 20 || value < 1)
                {
                    throw new ArgumentOutOfRangeException("NumTries");
                }
                numTries = value;
            }
        }

        /// <summary>
        /// Gets or sets the number of redirects that will be allowed to execute. The default value is <c>10</c>.
        /// See <see cref="P:Google.Apis.Http.ConfigurableMessageHandler.NumTries" /> for more information.
        /// </summary>
        public int NumRedirects
        {
            get
            {
                return numRedirects;
            }
            set
            {
                if (value > 20 || value < 1)
                {
                    throw new ArgumentOutOfRangeException("NumRedirects");
                }
                numRedirects = value;
            }
        }

        /// <summary>
        /// Gets or sets whether the handler should follow a redirect when a redirect response is received. Default 
        /// value is <c>true</c>.
        /// </summary>
        public bool FollowRedirect
        {
            get;
            set;
        }

        /// <summary>Gets or sets whether logging is enabled. Default value is <c>true</c>.</summary>
        public bool IsLoggingEnabled
        {
            get;
            set;
        }

        /// <summary>
        /// The request/response types to log.
        /// </summary>
        public LogEventType LogEvents
        {
            get;
            set;
        }

        /// <summary>Gets or sets the application name which will be used on the User-Agent header.</summary>
        public string ApplicationName
        {
            get;
            set;
        }

        /// <summary>Gets or sets the value set for the x-goog-api-client header.</summary>
        public string GoogleApiClientHeader
        {
            get;
            set;
        }

        /// <summary>
        /// The credential to apply to all requests made with this client,
        /// unless theres a specific call credential set.
        /// If <see cref="P:Google.Apis.Http.ConfigurableMessageHandler.Credential" /> implements <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />
        /// then it will also be included as a handler of an unsuccessful response.
        /// </summary>
        public IHttpExecuteInterceptor Credential
        {
            get;
            set;
        }

        /// <summary>Adds the specified handler to the list of unsuccessful response handlers.</summary>
        public void AddUnsuccessfulResponseHandler(IHttpUnsuccessfulResponseHandler handler)
        {
            lock (unsuccessfulResponseHandlersLock)
            {
                unsuccessfulResponseHandlers.Add(handler);
            }
        }

        /// <summary>Removes the specified handler from the list of unsuccessful response handlers.</summary>
        public void RemoveUnsuccessfulResponseHandler(IHttpUnsuccessfulResponseHandler handler)
        {
            lock (unsuccessfulResponseHandlersLock)
            {
                unsuccessfulResponseHandlers.Remove(handler);
            }
        }

        /// <summary>Adds the specified handler to the list of exception handlers.</summary>
        public void AddExceptionHandler(IHttpExceptionHandler handler)
        {
            lock (exceptionHandlersLock)
            {
                exceptionHandlers.Add(handler);
            }
        }

        /// <summary>Removes the specified handler from the list of exception handlers.</summary>
        public void RemoveExceptionHandler(IHttpExceptionHandler handler)
        {
            lock (exceptionHandlersLock)
            {
                exceptionHandlers.Remove(handler);
            }
        }

        /// <summary>Adds the specified interceptor to the list of execute interceptors.</summary>
        public void AddExecuteInterceptor(IHttpExecuteInterceptor interceptor)
        {
            lock (executeInterceptorsLock)
            {
                executeInterceptors.Add(interceptor);
            }
        }

        /// <summary>Removes the specified interceptor from the list of execute interceptors.</summary>
        public void RemoveExecuteInterceptor(IHttpExecuteInterceptor interceptor)
        {
            lock (executeInterceptorsLock)
            {
                executeInterceptors.Remove(interceptor);
            }
        }

        /// <summary>Constructs a new configurable message handler.</summary>
        public ConfigurableMessageHandler(HttpMessageHandler httpMessageHandler)
            : base(httpMessageHandler)
        {
            FollowRedirect = true;
            IsLoggingEnabled = true;
            LogEvents = (LogEventType.RequestUri | LogEventType.ResponseStatus | LogEventType.ResponseAbnormal);
        }

        private void LogHeaders(string initialText, HttpHeaders headers1, HttpHeaders headers2)
        {
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> enumerable = headers1;
            IEnumerable<KeyValuePair<string, IEnumerable<string>>> first = enumerable ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>();
            enumerable = headers2;
            List<KeyValuePair<string, IEnumerable<string>>> headers3 = first.Concat(enumerable ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>()).ToList();
            object[] args = new object[headers3.Count * 2];
            StringBuilder fmt = new StringBuilder(headers3.Count * 32);
            fmt.Append(initialText);
            StringBuilder argBuilder = new StringBuilder();
            for (int i = 0; i < headers3.Count; i++)
            {
                fmt.Append($"\n  [{{{i * 2}}}] '{{{1 + i * 2}}}'");
                args[i * 2] = headers3[i].Key;
                argBuilder.Clear();
                args[1 + i * 2] = string.Join("; ", headers3[i].Value);
            }
            InstanceLogger.Debug(fmt.ToString(), args);
        }

        private async Task LogBody(string fmtText, HttpContent content)
        {
            byte[] array = (content == null) ? new byte[0] : (await content.ReadAsByteArrayAsync().ConfigureAwait(continueOnCapturedContext: false));
            byte[] bodyBytes = array;
            char[] bodyChars = new char[bodyBytes.Length];
            for (int i = 0; i < bodyBytes.Length; i++)
            {
                byte b = bodyBytes[i];
                bodyChars[i] = (char)((b >= 32 && b <= 126) ? b : 46);
            }
            InstanceLogger.Debug(fmtText, new string(bodyChars));
        }

        /// <summary>
        /// The main logic of sending a request to the server. This send method adds the User-Agent header to a request
        /// with <see cref="P:Google.Apis.Http.ConfigurableMessageHandler.ApplicationName" /> and the library version. It also calls interceptors before each attempt,
        /// and unsuccessful response handler or exception handlers when abnormal response or exception occurred.
        /// </summary>
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            bool loggable = IsLoggingEnabled && InstanceLogger.IsDebugEnabled;
            string loggingRequestId = "";
            if (loggable)
            {
                loggingRequestId = Interlocked.Increment(ref _loggingRequestId).ToString("X8");
            }
            int triesRemaining = NumTries;
            int redirectRemaining = NumRedirects;
            string userAgent = ((ApplicationName == null) ? "" : (ApplicationName + " ")) + UserAgentSuffix;
            request.Headers.Add("User-Agent", userAgent);
            string apiClientHeader = GoogleApiClientHeader;
            if (apiClientHeader != null)
            {
                request.Headers.Add("x-goog-api-client", apiClientHeader);
            }
            HttpResponseMessage response = null;
            Exception lastException;
            do
            {
                response?.Dispose();
                response = null;
                lastException = null;
                cancellationToken.ThrowIfCancellationRequested();
                List<IHttpExecuteInterceptor> interceptors;
                lock (executeInterceptorsLock)
                {
                    interceptors = executeInterceptors.ToList();
                }
                if (request.Properties.TryGetValue("__ExecuteInterceptorKey", out object interceptorsValue))
                {
                    List<IHttpExecuteInterceptor> perCallinterceptors = interceptorsValue as List<IHttpExecuteInterceptor>;
                    if (perCallinterceptors != null)
                    {
                        interceptors.AddRange(perCallinterceptors);
                    }
                }
                foreach (IHttpExecuteInterceptor item in interceptors)
                {
                    await item.InterceptAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                }
                await CredentialInterceptAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                if (loggable)
                {
                    if ((LogEvents & LogEventType.RequestUri) != 0)
                    {
                        InstanceLogger.Debug("Request[{0}] (triesRemaining={1}) URI: '{2}'", loggingRequestId, triesRemaining, request.RequestUri);
                    }
                    if ((LogEvents & LogEventType.RequestHeaders) != 0)
                    {
                        LogHeaders("Request[" + loggingRequestId + "] Headers:", request.Headers, request.Content?.Headers);
                    }
                    if ((LogEvents & LogEventType.RequestBody) != 0)
                    {
                        await LogBody("Request[" + loggingRequestId + "] Body: '{0}'", request.Content).ConfigureAwait(continueOnCapturedContext: false);
                    }
                }
                try
                {
                    response = await base.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }
                if (response == null || response.StatusCode >= HttpStatusCode.BadRequest || response.StatusCode < HttpStatusCode.OK)
                {
                    triesRemaining--;
                }
                bool flag;
                if (response == null)
                {
                    bool exceptionHandled = false;
                    List<IHttpExceptionHandler> handlers2;
                    lock (exceptionHandlersLock)
                    {
                        handlers2 = exceptionHandlers.ToList();
                    }
                    if (request.Properties.TryGetValue("__ExceptionHandlerKey", out object handlersValue2))
                    {
                        List<IHttpExceptionHandler> perCallHandlers2 = handlersValue2 as List<IHttpExceptionHandler>;
                        if (perCallHandlers2 != null)
                        {
                            handlers2.AddRange(perCallHandlers2);
                        }
                    }
                    foreach (IHttpExceptionHandler item2 in handlers2)
                    {
                        flag = exceptionHandled;
                        exceptionHandled = (flag | await item2.HandleExceptionAsync(new HandleExceptionArgs
                        {
                            Request = request,
                            Exception = lastException,
                            TotalTries = NumTries,
                            CurrentFailedTry = NumTries - triesRemaining,
                            CancellationToken = cancellationToken
                        }).ConfigureAwait(continueOnCapturedContext: false));
                    }
                    if (!exceptionHandled)
                    {
                        InstanceLogger.Error(lastException, "Response[{0}] Exception was thrown while executing a HTTP request and it wasn't handled", loggingRequestId);
                        throw lastException;
                    }
                    if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                    {
                        InstanceLogger.Debug("Response[{0}] Exception {1} was thrown, but it was handled by an exception handler", loggingRequestId, lastException.Message);
                    }
                    continue;
                }
                if (loggable)
                {
                    if ((LogEvents & LogEventType.ResponseStatus) != 0)
                    {
                        InstanceLogger.Debug("Response[{0}] Response status: {1} '{2}'", loggingRequestId, response.StatusCode, response.ReasonPhrase);
                    }
                    if ((LogEvents & LogEventType.ResponseHeaders) != 0)
                    {
                        LogHeaders("Response[" + loggingRequestId + "] Headers:", response.Headers, response.Content?.Headers);
                    }
                    if ((LogEvents & LogEventType.ResponseBody) != 0)
                    {
                        await LogBody("Response[" + loggingRequestId + "] Body: '{0}'", response.Content).ConfigureAwait(continueOnCapturedContext: false);
                    }
                }
                if (response.IsSuccessStatusCode)
                {
                    triesRemaining = 0;
                    continue;
                }
                flag = false;
                List<IHttpUnsuccessfulResponseHandler> handlers;
                lock (unsuccessfulResponseHandlersLock)
                {
                    handlers = unsuccessfulResponseHandlers.ToList();
                }
                if (request.Properties.TryGetValue("__UnsuccessfulResponseHandlerKey", out object handlersValue))
                {
                    List<IHttpUnsuccessfulResponseHandler> perCallHandlers = handlersValue as List<IHttpUnsuccessfulResponseHandler>;
                    if (perCallHandlers != null)
                    {
                        handlers.AddRange(perCallHandlers);
                    }
                }
                HandleUnsuccessfulResponseArgs handlerArgs = new HandleUnsuccessfulResponseArgs
                {
                    Request = request,
                    Response = response,
                    TotalTries = NumTries,
                    CurrentFailedTry = NumTries - triesRemaining,
                    CancellationToken = cancellationToken
                };
                bool flag2;
                foreach (IHttpUnsuccessfulResponseHandler handler in handlers)
                {
                    try
                    {
                        flag2 = flag;
                        flag = (flag2 | await handler.HandleResponseAsync(handlerArgs).ConfigureAwait(continueOnCapturedContext: false));
                    }
                    catch when (DisposeAndReturnFalse(response))
                    {
                    }
                }
                flag2 = flag;
                if (!(flag2 | await CredentialHandleResponseAsync(handlerArgs).ConfigureAwait(continueOnCapturedContext: false)))
                {
                    if (FollowRedirect && HandleRedirect(response))
                    {
                        if (redirectRemaining-- == 0)
                        {
                            triesRemaining = 0;
                        }
                        if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                        {
                            InstanceLogger.Debug("Response[{0}] Redirect response was handled successfully. Redirect to {1}", loggingRequestId, response.Headers.Location);
                        }
                    }
                    else
                    {
                        if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                        {
                            InstanceLogger.Debug("Response[{0}] An abnormal response wasn't handled. Status code is {1}", loggingRequestId, response.StatusCode);
                        }
                        triesRemaining = 0;
                    }
                }
                else if (loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
                {
                    InstanceLogger.Debug("Response[{0}] An abnormal response was handled by an unsuccessful response handler. Status Code is {1}", loggingRequestId, response.StatusCode);
                }
            }
            while (triesRemaining > 0);
            if (response == null)
            {
                InstanceLogger.Error(lastException, "Request[{0}] Exception was thrown while executing a HTTP request", loggingRequestId);
                throw lastException;
            }
            if (!response.IsSuccessStatusCode && loggable && (LogEvents & LogEventType.ResponseAbnormal) != 0)
            {
                InstanceLogger.Debug("Response[{0}] Abnormal response is being returned. Status Code is {1}", loggingRequestId, response.StatusCode);
            }
            return response;
            bool DisposeAndReturnFalse(IDisposable disposable)
            {
                disposable.Dispose();
                return false;
            }
        }

        private async Task CredentialInterceptAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            IHttpExecuteInterceptor effectiveCredential = GetEffectiveCredential(request);
            if (effectiveCredential != null)
            {
                await effectiveCredential.InterceptAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
            }
        }

        private async Task<bool> CredentialHandleResponseAsync(HandleUnsuccessfulResponseArgs args)
        {
            IHttpUnsuccessfulResponseHandler handler = GetEffectiveCredential(args.Request) as IHttpUnsuccessfulResponseHandler;
            if (handler != null)
            {
                return await handler.HandleResponseAsync(args).ConfigureAwait(continueOnCapturedContext: false);
            }
            return false;
        }

        private IHttpExecuteInterceptor GetEffectiveCredential(HttpRequestMessage request)
        {
            if (request.Properties.TryGetValue("__CredentialKey", out object cred))
            {
                IHttpExecuteInterceptor callCredential = cred as IHttpExecuteInterceptor;
                if (callCredential != null)
                {
                    return callCredential;
                }
            }
            return Credential;
        }

        /// <summary>
        /// Handles redirect if the response's status code is redirect, redirects are turned on, and the header has
        /// a location.
        /// When the status code is <c>303</c> the method on the request is changed to a GET as per the RFC2616 
        /// specification. On a redirect, it also removes the <c>Authorization</c> and all <c>If-*</c> request headers.
        /// </summary>
        /// <returns> Whether this method changed the request and handled redirect successfully. </returns>
        private bool HandleRedirect(HttpResponseMessage message)
        {
            Uri uri = message.Headers.Location;
            if (!message.IsRedirectStatusCode() || uri == null)
            {
                return false;
            }
            HttpRequestMessage request = message.RequestMessage;
            request.RequestUri = new Uri(request.RequestUri, uri);
            if (message.StatusCode == HttpStatusCode.SeeOther)
            {
                request.Method = HttpMethod.Get;
            }
            request.Headers.Remove("Authorization");
            request.Headers.IfMatch.Clear();
            request.Headers.IfNoneMatch.Clear();
            request.Headers.IfModifiedSince = null;
            request.Headers.IfUnmodifiedSince = null;
            request.Headers.Remove("If-Range");
            return true;
        }
    }
}
