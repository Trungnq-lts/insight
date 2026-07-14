using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Http
{
    /// <summary>
    /// An HttpMessageHandler that (conditionally) intercepts response streams, allowing inline
    /// stream processing. An interceptor provider function is fetched from each request via the
    /// <see cref="F:Google.Apis.Http.ConfigurableMessageHandler.ResponseStreamInterceptorProviderKey" /> property;
    /// if the property is not present on the request (or is null), the response will definitely not be
    /// intercepted. If the property is present and non-null, the interceptor provider is called for
    /// the response. This may return a null reference, indicating that interception isn't required, and
    /// the response can be returned as-is. Otherwise, we use a <see cref="T:Google.Apis.Http.StreamReplacingHttpContent" />
    /// with an intercepting stream which passes all data read to the interceptor.
    /// </summary>
    internal sealed class StreamInterceptionHandler : DelegatingHandler
    {
        private sealed class InterceptingStream : Stream
        {
            private readonly Stream _original;

            private readonly StreamInterceptor _interceptor;

            public override bool CanRead => true;

            public override bool CanSeek => false;

            public override bool CanWrite => false;

            public override long Length => _original.Length;

            public override long Position
            {
                get
                {
                    return _original.Position;
                }
                set
                {
                    throw new NotSupportedException();
                }
            }

            internal InterceptingStream(Stream original, StreamInterceptor interceptor)
            {
                _original = original;
                _interceptor = interceptor;
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                int ret = _original.Read(buffer, offset, count);
                _interceptor(buffer, offset, ret);
                return ret;
            }

            public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            {
                int ret = await _original.ReadAsync(buffer, offset, count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                _interceptor(buffer, offset, ret);
                return ret;
            }

            protected override void Dispose(bool disposing)
            {
                _original.Dispose();
            }

            public override void Flush()
            {
                _original.Flush();
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                throw new NotSupportedException();
            }

            public override void SetLength(long value)
            {
                throw new NotSupportedException();
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                throw new NotSupportedException();
            }
        }

        internal StreamInterceptionHandler(HttpMessageHandler handler)
            : base(handler)
        {
        }

        /// <summary>
        /// For each request, check whether we 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Task<HttpResponseMessage> responseTask = base.SendAsync(request, cancellationToken);
            Func<HttpResponseMessage, StreamInterceptor> provider = GetInterceptorProvider(request);
            if (provider != null)
            {
                return ReplaceAsync(responseTask, provider);
            }
            return responseTask;
        }

        private async Task<HttpResponseMessage> ReplaceAsync(Task<HttpResponseMessage> responseTask, Func<HttpResponseMessage, StreamInterceptor> interceptorProvider)
        {
            HttpResponseMessage response = await responseTask.ConfigureAwait(continueOnCapturedContext: false);
            StreamInterceptor interceptor = interceptorProvider(response);
            if (interceptor != null)
            {
                response.Content = new StreamReplacingHttpContent(response.Content, (Stream stream) => new InterceptingStream(stream, interceptor));
            }
            return response;
        }

        internal static Func<HttpResponseMessage, StreamInterceptor> GetInterceptorProvider(HttpRequestMessage request)
        {
            request.Properties.TryGetValue("__ResponseStreamInterceptorProviderKey", out object property);
            return property as Func<HttpResponseMessage, StreamInterceptor>;
        }
    }
}
