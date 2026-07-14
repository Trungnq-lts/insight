using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>Information about a Drive user.</summary>
    public class User : IDirectResponseSchema
    {
        /// <summary>A plain text displayable name for this user.</summary>
        [JsonProperty("displayName")]
        public virtual string DisplayName
        {
            get;
            set;
        }

        /// <summary>The email address of the user. This may not be present in certain contexts if the user has not made
        /// their email address visible to the requester.</summary>
        [JsonProperty("emailAddress")]
        public virtual string EmailAddress
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#user".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>Whether this user is the requesting user.</summary>
        [JsonProperty("me")]
        public virtual bool? Me
        {
            get;
            set;
        }

        /// <summary>The user's ID as visible in Permission resources.</summary>
        [JsonProperty("permissionId")]
        public virtual string PermissionId
        {
            get;
            set;
        }

        /// <summary>A link to the user's profile photo, if available.</summary>
        [JsonProperty("photoLink")]
        public virtual string PhotoLink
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
