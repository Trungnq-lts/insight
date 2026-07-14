using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>A change to a file or shared drive.</summary>
    public class Change : IDirectResponseSchema
    {
        /// <summary>The type of the change. Possible values are file and drive.</summary>
        [JsonProperty("changeType")]
        public virtual string ChangeType
        {
            get;
            set;
        }

        /// <summary>The updated state of the shared drive. Present if the changeType is drive, the user is still a
        /// member of the shared drive, and the shared drive has not been deleted.</summary>
        [JsonProperty("drive")]
        public virtual Drive Drive
        {
            get;
            set;
        }

        /// <summary>The ID of the shared drive associated with this change.</summary>
        [JsonProperty("driveId")]
        public virtual string DriveId
        {
            get;
            set;
        }

        /// <summary>The updated state of the file. Present if the type is file and the file has not been removed from
        /// this list of changes.</summary>
        [JsonProperty("file")]
        public virtual File File
        {
            get;
            set;
        }

        /// <summary>The ID of the file which has changed.</summary>
        [JsonProperty("fileId")]
        public virtual string FileId
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#change".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>Whether the file or shared drive has been removed from this list of changes, for example by
        /// deletion or loss of access.</summary>
        [JsonProperty("removed")]
        public virtual bool? Removed
        {
            get;
            set;
        }

        /// <summary>Deprecated - use drive instead.</summary>
        [JsonProperty("teamDrive")]
        public virtual TeamDrive TeamDrive
        {
            get;
            set;
        }

        /// <summary>Deprecated - use driveId instead.</summary>
        [JsonProperty("teamDriveId")]
        public virtual string TeamDriveId
        {
            get;
            set;
        }

        /// <summary>The time of this change (RFC 3339 date-time).</summary>
        [JsonProperty("time")]
        public virtual string TimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Change.TimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? Time
        {
            get
            {
                return Utilities.GetDateTimeFromString(TimeRaw);
            }
            set
            {
                TimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>Deprecated - use changeType instead.</summary>
        [JsonProperty("type")]
        public virtual string Type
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
