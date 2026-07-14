using Google.Apis.Requests;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>A list of revisions of a file.</summary>
    public class RevisionList : IDirectResponseSchema
    {
        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#revisionList".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The page token for the next page of revisions. This will be absent if the end of the revisions list
        /// has been reached. If the token is rejected for any reason, it should be discarded, and pagination should be
        /// restarted from the first page of results.</summary>
        [JsonProperty("nextPageToken")]
        public virtual string NextPageToken
        {
            get;
            set;
        }

        /// <summary>The list of revisions. If nextPageToken is populated, then this list may be incomplete and an
        /// additional page of results should be fetched.</summary>
        [JsonProperty("revisions")]
        public virtual IList<Revision> Revisions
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
