using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Util
{
    /// <summary>
    /// Calls to Google Api return StandardResponses as Json with
    /// two properties Data, being the return type of the method called
    /// and Error, being any errors that occure.
    /// </summary>
    public sealed class StandardResponse<InnerType>
    {
        /// <summary>May be null if call failed.</summary>
        [JsonProperty("data")]
        public InnerType Data
        {
            get;
            set;
        }

        /// <summary>May be null if call succedded.</summary>
        [JsonProperty("error")]
        public RequestError Error
        {
            get;
            set;
        }
    }
}
