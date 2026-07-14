using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>A comment on a file.</summary>
    public class Comment : IDirectResponseSchema
    {
        /// <summary>The file content to which the comment refers, typically within the anchor region. For a text file,
        /// for example, this would be the text at the location of the comment.</summary>
        public class QuotedFileContentData
        {
            /// <summary>The MIME type of the quoted content.</summary>
            [JsonProperty("mimeType")]
            public virtual string MimeType
            {
                get;
                set;
            }

            /// <summary>The quoted content itself. This is interpreted as plain text if set through the API.</summary>
            [JsonProperty("value")]
            public virtual string Value
            {
                get;
                set;
            }
        }

        /// <summary>A region of the document represented as a JSON string. See anchor documentation for details on how
        /// to define and interpret anchor properties.</summary>
        [JsonProperty("anchor")]
        public virtual string Anchor
        {
            get;
            set;
        }

        /// <summary>The author of the comment. The author's email address and permission ID will not be
        /// populated.</summary>
        [JsonProperty("author")]
        public virtual User Author
        {
            get;
            set;
        }

        /// <summary>The plain text content of the comment. This field is used for setting the content, while
        /// htmlContent should be displayed.</summary>
        [JsonProperty("content")]
        public virtual string Content
        {
            get;
            set;
        }

        /// <summary>The time at which the comment was created (RFC 3339 date-time).</summary>
        [JsonProperty("createdTime")]
        public virtual string CreatedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Comment.CreatedTimeRaw" />.</summary>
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

        /// <summary>Whether the comment has been deleted. A deleted comment has no content.</summary>
        [JsonProperty("deleted")]
        public virtual bool? Deleted
        {
            get;
            set;
        }

        /// <summary>The content of the comment with HTML formatting.</summary>
        [JsonProperty("htmlContent")]
        public virtual string HtmlContent
        {
            get;
            set;
        }

        /// <summary>The ID of the comment.</summary>
        [JsonProperty("id")]
        public virtual string Id
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#comment".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The last time the comment or any of its replies was modified (RFC 3339 date-time).</summary>
        [JsonProperty("modifiedTime")]
        public virtual string ModifiedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Comment.ModifiedTimeRaw" />.</summary>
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

        /// <summary>The file content to which the comment refers, typically within the anchor region. For a text file,
        /// for example, this would be the text at the location of the comment.</summary>
        [JsonProperty("quotedFileContent")]
        public virtual QuotedFileContentData QuotedFileContent
        {
            get;
            set;
        }

        /// <summary>The full list of replies to the comment in chronological order.</summary>
        [JsonProperty("replies")]
        public virtual IList<Reply> Replies
        {
            get;
            set;
        }

        /// <summary>Whether the comment has been resolved by one of its replies.</summary>
        [JsonProperty("resolved")]
        public virtual bool? Resolved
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
