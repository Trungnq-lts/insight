using System.Net;
using System.Net.Http;

namespace Google.Apis.Http
{
    /// <summary>
    /// Extension methods to <see cref="T:System.Net.Http.HttpRequestMessage" /> and 
    /// <see cref="T:System.Net.Http.HttpResponseMessage" />.
    /// </summary>
    public static class HttpExtenstions
    {
        /// <summary>Returns <c>true</c> if the response contains one of the redirect status codes.</summary>
        internal static bool IsRedirectStatusCode(this HttpResponseMessage message)
        {
            HttpStatusCode statusCode = message.StatusCode;
            if ((uint)(statusCode - 301) <= 2u || statusCode == HttpStatusCode.TemporaryRedirect)
            {
                return true;
            }
            return false;
        }

        /// <summary>A Google.Apis utility method for setting an empty HTTP content.</summary>
        public static HttpContent SetEmptyContent(this HttpRequestMessage request)
        {
            request.Content = new ByteArrayContent(new byte[0]);
            request.Content.Headers.ContentLength = 0L;
            return request.Content;
        }
    }
}
