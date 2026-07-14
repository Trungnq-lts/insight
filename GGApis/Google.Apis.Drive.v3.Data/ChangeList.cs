using Google.Apis.Requests;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>A list of changes for a user.</summary>
    public class ChangeList : IDirectResponseSchema
    {
        /// <summary>The list of changes. If nextPageToken is populated, then this list may be incomplete and an
        /// additional page of results should be fetched.</summary>
        [JsonProperty("changes")]
        public virtual IList<Change> Changes
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#changeList".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The starting page token for future changes. This will be present only if the end of the current
        /// changes list has been reached.</summary>
        [JsonProperty("newStartPageToken")]
        public virtual string NewStartPageToken
        {
            get;
            set;
        }

        /// <summary>The page token for the next page of changes. This will be absent if the end of the changes list has
        /// been reached. If the token is rejected for any reason, it should be discarded, and pagination should be
        /// restarted from the first page of results.</summary>
        [JsonProperty("nextPageToken")]
        public virtual string NextPageToken
        {
            get;
            set;
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag
        {
            get;
            set;
        }
    }
}
