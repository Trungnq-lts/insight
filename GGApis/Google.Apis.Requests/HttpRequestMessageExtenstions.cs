using Google.Apis.Services;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Google.Apis.Requests
{
    /// <summary>Extension methods to <see cref="T:System.Net.Http.HttpRequestMessage" />.</summary>
    internal static class HttpRequestMessageExtenstions
    {
        /// <summary>
        /// Sets the content of the request by the given body and the the required GZip configuration.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="service">The service.</param>
        /// <param name="body">The body of the future request. If <c>null</c> do nothing.</param>
        /// <param name="gzipEnabled">
        /// Indicates if the content will be wrapped in a GZip stream, or a regular string stream will be used.
        /// </param>
        internal static void SetRequestSerailizedContent(this HttpRequestMessage request, IClientService service, object body, bool gzipEnabled)
        {
            if (body != null)
            {
                HttpContent content2 = null;
                string mediaType = "application/" + service.Serializer.Format;
                string serializedObject = service.SerializeObject(body);
                if (gzipEnabled)
                {
                    content2 = CreateZipContent(serializedObject);
                    content2.Headers.ContentType = new MediaTypeHeaderValue(mediaType)
                    {
                        CharSet = Encoding.UTF8.WebName
                    };
                }
                else
                {
                    content2 = new StringContent(serializedObject, Encoding.UTF8, mediaType);
                }
                request.Content = content2;
            }
        }

        /// <summary>Creates a GZip content based on the given content.</summary>
        /// <param name="content">Content to GZip.</param>
        /// <returns>GZiped HTTP content.</returns>
        internal static HttpContent CreateZipContent(string content)
        {
            return new StreamContent(CreateGZipStream(content))
            {
                Headers =
                {
                    ContentEncoding =
                    {
                        "gzip"
                    }
                }
            };
        }

        /// <summary>Creates a GZip stream by the given serialized object.</summary>
        private static Stream CreateGZipStream(string serializedObject)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(serializedObject);
            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(ms, CompressionMode.Compress, leaveOpen: true))
                {
                    gzip.Write(bytes, 0, bytes.Length);
                }
                ms.Position = 0L;
                byte[] compressed = new byte[ms.Length];
                ms.Read(compressed, 0, compressed.Length);
                return new MemoryStream(compressed);
            }
        }
    }
}
