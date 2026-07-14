using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Google.Apis.Http
{
    /// <summary>
    /// An HttpContent based on an existing one, but allowing the stream to be replaced.
    /// This is similar to StreamContent, but it defers the stream creation until it's requested by the client.
    /// (An alternative would be to use StreamContent with a custom stream that only retrieved the stream when
    /// first used.) Headers are copied from the original content.
    /// </summary>
    internal sealed class StreamReplacingHttpContent : HttpContent
    {
        private readonly HttpContent _originalContent;

        private readonly Func<Stream, Stream> _replacement;

        private bool _streamCreated;

        internal StreamReplacingHttpContent(HttpContent originalContent, Func<Stream, Stream> replacement)
        {
            _originalContent = originalContent;
            _replacement = replacement;
            foreach (KeyValuePair<string, IEnumerable<string>> header in originalContent.Headers)
            {
                base.Headers.Add(header.Key, header.Value);
            }
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0L;
            return false;
        }

        protected override async Task<Stream> CreateContentReadStreamAsync()
        {
            if (_streamCreated)
            {
                throw new InvalidOperationException("Cannot read content stream more than once");
            }
            _streamCreated = true;
            Stream originalStream = await _originalContent.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
            return _replacement(originalStream);
        }

        protected override async Task SerializeToStreamAsync(Stream stream, TransportContext context)
        {
            using (Stream contentStream = await CreateContentReadStreamAsync().ConfigureAwait(continueOnCapturedContext: false))
            {
                await contentStream.CopyToAsync(stream).ConfigureAwait(continueOnCapturedContext: false);
            }
        }
    }
}
