using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Http
{
    /// <summary>
    /// An HttpMessageHandler that performs decompression for Deflate and Gzip content.
    /// </summary>
    internal sealed class GzipDeflateHandler : DelegatingHandler
    {
        private const string GzipEncoding = "gzip";

        private const string DeflateEncoding = "deflate";

        private static readonly StringWithQualityHeaderValue s_gzipAcceptHeader = new StringWithQualityHeaderValue("gzip");

        private static readonly StringWithQualityHeaderValue s_deflateAcceptHeader = new StringWithQualityHeaderValue("deflate");

        private static readonly Func<Stream, Stream> s_gzipReplacement = (Stream original) => new GZipStream(original, CompressionMode.Decompress);

        private static readonly Func<Stream, Stream> s_deflateReplacement = (Stream original) => new DeflateStream(original, CompressionMode.Decompress);

        internal GzipDeflateHandler(HttpMessageHandler innerHandler)
            : base(innerHandler)
        {
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.AcceptEncoding.Add(s_gzipAcceptHeader);
            request.Headers.AcceptEncoding.Add(s_deflateAcceptHeader);
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
            HttpContent originalContent = response.Content;
            string lastContentEncoding = originalContent.Headers.ContentEncoding.LastOrDefault();
            Func<Stream, Stream> replacement = (lastContentEncoding == "gzip") ? s_gzipReplacement : ((lastContentEncoding == "deflate") ? s_deflateReplacement : null);
            if (replacement != null)
            {
                response.Content = new StreamReplacingHttpContent(originalContent, replacement);
                HttpContentHeaders headers = response.Content.Headers;
                headers.ContentLength = null;
                headers.ContentEncoding.Clear();
                string previous = null;
                {
                    foreach (string item in originalContent.Headers.ContentEncoding)
                    {
                        if (previous != null)
                        {
                            headers.ContentEncoding.Add(previous);
                        }
                        previous = item;
                    }
                    return response;
                }
            }
            return response;
        }
    }
}
