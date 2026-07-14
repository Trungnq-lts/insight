using Google.Apis.Json;
using Google.Apis.Requests;
using Google.Apis.Services;
using Google.Apis.Util;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace Google.Apis.Media
{
    /// <summary>
    /// Common error handling code for the Media API.
    /// </summary>
    internal static class MediaApiErrorHandling
    {
        /// <summary>
        /// Creates a suitable exception for an HTTP response, attempting to parse the body as
        /// JSON but falling back to just using the text as the message.
        /// </summary>
        internal static Task<GoogleApiException> ExceptionForResponseAsync(IClientService service, HttpResponseMessage response)
        {
            return ExceptionForResponseAsync(service.Serializer, service.Name, response);
        }

        /// <summary>
        /// Creates a suitable exception for an HTTP response, attempting to parse the body as
        /// JSON but falling back to just using the text as the message.
        /// </summary>
        internal static async Task<GoogleApiException> ExceptionForResponseAsync(ISerializer serializer, string name, HttpResponseMessage response)
        {
            string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
            RequestError parsedError = null;
            string message = responseText;
            try
            {
                StandardResponse<object> parsedResponse = (serializer ?? NewtonsoftJsonSerializer.Instance).Deserialize<StandardResponse<object>>(responseText);
                if (parsedResponse != null && parsedResponse.Error != null)
                {
                    parsedError = parsedResponse.Error;
                    message = parsedError.ToString();
                }
            }
            catch (JsonException)
            {
            }
            return new GoogleApiException(name ?? "", message)
            {
                Error = parsedError,
                HttpStatusCode = response.StatusCode
            };
        }
    }
}
