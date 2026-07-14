using Google.Apis.Requests;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>A list of files.</summary>
    public class FileList : IDirectResponseSchema
    {
        /// <summary>The list of files. If nextPageToken is populated, then this list may be incomplete and an
        /// additional page of results should be fetched.</summary>
        [JsonProperty("files")]
        public virtual IList<File> Files
        {
            get;
            set;
        }

        /// <summary>Whether the search process was incomplete. If true, then some search results may be missing, since
        /// all documents were not searched. This may occur when searching multiple drives with the "allDrives" corpora,
        /// but all corpora could not be searched. When this happens, it is suggested that clients narrow their query by
        /// choosing a different corpus such as "user" or "drive".</summary>
        [JsonProperty("incompleteSearch")]
        public virtual bool? IncompleteSearch
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#fileList".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The page token for the next page of files. This will be absent if the end of the files list has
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
