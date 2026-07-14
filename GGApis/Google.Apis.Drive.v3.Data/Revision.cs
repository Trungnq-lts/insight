using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>The metadata for a revision to a file.</summary>
    public class Revision : IDirectResponseSchema
    {
        /// <summary>Links for exporting Google Docs to specific formats.</summary>
        [JsonProperty("exportLinks")]
        public virtual IDictionary<string, string> ExportLinks
        {
            get;
            set;
        }

        /// <summary>The ID of the revision.</summary>
        [JsonProperty("id")]
        public virtual string Id
        {
            get;
            set;
        }

        /// <summary>Whether to keep this revision forever, even if it is no longer the head revision. If not set, the
        /// revision will be automatically purged 30 days after newer content is uploaded. This can be set on a maximum
        /// of 200 revisions for a file. This field is only applicable to files with binary content in Drive.</summary>
        [JsonProperty("keepForever")]
        public virtual bool? KeepForever
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#revision".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The last user to modify this revision.</summary>
        [JsonProperty("lastModifyingUser")]
        public virtual User LastModifyingUser
        {
            get;
            set;
        }

        /// <summary>The MD5 checksum of the revision's content. This is only applicable to files with binary content in
        /// Drive.</summary>
        [JsonProperty("md5Checksum")]
        public virtual string Md5Checksum
        {
            get;
            set;
        }

        /// <summary>The MIME type of the revision.</summary>
        [JsonProperty("mimeType")]
        public virtual string MimeType
        {
            get;
            set;
        }

        /// <summary>The last time the revision was modified (RFC 3339 date-time).</summary>
        [JsonProperty("modifiedTime")]
        public virtual string ModifiedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Revision.ModifiedTimeRaw" />.</summary>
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

        /// <summary>The original filename used to create this revision. This is only applicable to files with binary
        /// content in Drive.</summary>
        [JsonProperty("originalFilename")]
        public virtual string OriginalFilename
        {
            get;
            set;
        }

        /// <summary>Whether subsequent revisions will be automatically republished. This is only applicable to Google
        /// Docs.</summary>
        [JsonProperty("publishAuto")]
        public virtual bool? PublishAuto
        {
            get;
            set;
        }

        /// <summary>Whether this revision is published. This is only applicable to Google Docs.</summary>
        [JsonProperty("published")]
        public virtual bool? Published
        {
            get;
            set;
        }

        /// <summary>Whether this revision is published outside the domain. This is only applicable to Google
        /// Docs.</summary>
        [JsonProperty("publishedOutsideDomain")]
        public virtual bool? PublishedOutsideDomain
        {
            get;
            set;
        }

        /// <summary>The size of the revision's content in bytes. This is only applicable to files with binary content
        /// in Drive.</summary>
        [JsonProperty("size")]
        public virtual long? Size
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
