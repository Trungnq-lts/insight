using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>A reply to a comment on a file.</summary>
    public class Reply : IDirectResponseSchema
    {
        /// <summary>The action the reply performed to the parent comment. Valid values are: - resolve -
        /// reopen</summary>
        [JsonProperty("action")]
        public virtual string Action
        {
            get;
            set;
        }

        /// <summary>The author of the reply. The author's email address and permission ID will not be
        /// populated.</summary>
        [JsonProperty("author")]
        public virtual User Author
        {
            get;
            set;
        }

        /// <summary>The plain text content of the reply. This field is used for setting the content, while htmlContent
        /// should be displayed. This is required on creates if no action is specified.</summary>
        [JsonProperty("content")]
        public virtual string Content
        {
            get;
            set;
        }

        /// <summary>The time at which the reply was created (RFC 3339 date-time).</summary>
        [JsonProperty("createdTime")]
        public virtual string CreatedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Reply.CreatedTimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? CreatedTime
        {
            get
            {
                return Utilities.GetDateTimeFromString(CreatedTimeRaw);
            }
            set
            {
                CreatedTimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>Whether the reply has been deleted. A deleted reply has no content.</summary>
        [JsonProperty("deleted")]
        public virtual bool? Deleted
        {
            get;
            set;
        }

        /// <summary>The content of the reply with HTML formatting.</summary>
        [JsonProperty("htmlContent")]
        public virtual string HtmlContent
        {
            get;
            set;
        }

        /// <summary>The ID of the reply.</summary>
        [JsonProperty("id")]
        public virtual string Id
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#reply".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The last time the reply was modified (RFC 3339 date-time).</summary>
        [JsonProperty("modifiedTime")]
        public virtual string ModifiedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Reply.ModifiedTimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? ModifiedTime
        {
            get
            {
                return Utilities.GetDateTimeFromString(ModifiedTimeRaw);
            }
            set
            {
                ModifiedTimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>The ETag of the item.</summary>
        public virtual string ETag
        {
            get;
            set;
        }
    }
}
