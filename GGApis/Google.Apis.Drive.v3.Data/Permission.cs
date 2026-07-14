using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>A permission for a file. A permission grants a user, group, domain or the world access to a file or a
    /// folder hierarchy.</summary>
    public class Permission : IDirectResponseSchema
    {
        public class PermissionDetailsData
        {
            /// <summary>Whether this permission is inherited. This field is always populated. This is an output-only
            /// field.</summary>
            [JsonProperty("inherited")]
            public virtual bool? Inherited
            {
                get;
                set;
            }

            /// <summary>The ID of the item from which this permission is inherited. This is an output-only
            /// field.</summary>
            [JsonProperty("inheritedFrom")]
            public virtual string InheritedFrom
            {
                get;
                set;
            }

            /// <summary>The permission type for this user. While new values may be added in future, the following are
            /// currently possible: - file - member</summary>
            [JsonProperty("permissionType")]
            public virtual string PermissionType
            {
                get;
                set;
            }

            /// <summary>The primary role for this user. While new values may be added in the future, the following are
            /// currently possible: - organizer - fileOrganizer - writer - commenter - reader</summary>
            [JsonProperty("role")]
            public virtual string Role
            {
                get;
                set;
            }
        }

        public class TeamDrivePermissionDetailsData
        {
            /// <summary>Deprecated - use permissionDetails/inherited instead.</summary>
            [JsonProperty("inherited")]
            public virtual bool? Inherited
            {
                get;
                set;
            }

            /// <summary>Deprecated - use permissionDetails/inheritedFrom instead.</summary>
            [JsonProperty("inheritedFrom")]
            public virtual string InheritedFrom
            {
                get;
                set;
            }

            /// <summary>Deprecated - use permissionDetails/role instead.</summary>
            [JsonProperty("role")]
            public virtual string Role
            {
                get;
                set;
            }

            /// <summary>Deprecated - use permissionDetails/permissionType instead.</summary>
            [JsonProperty("teamDrivePermissionType")]
            public virtual string TeamDrivePermissionType
            {
                get;
                set;
            }
        }

        /// <summary>Whether the permission allows the file to be discovered through search. This is only applicable for
        /// permissions of type domain or anyone.</summary>
        [JsonProperty("allowFileDiscovery")]
        public virtual bool? AllowFileDiscovery
        {
            get;
            set;
        }

        /// <summary>Whether the account associated with this permission has been deleted. This field only pertains to
        /// user and group permissions.</summary>
        [JsonProperty("deleted")]
        public virtual bool? Deleted
        {
            get;
            set;
        }

        /// <summary>The "pretty" name of the value of the permission. The following is a list of examples for each type
        /// of permission: - user - User's full name, as defined for their Google account, such as "Joe Smith." - group
        /// - Name of the Google Group, such as "The Company Administrators." - domain - String domain name, such as
        /// "thecompany.com." - anyone - No displayName is present.</summary>
        [JsonProperty("displayName")]
        public virtual string DisplayName
        {
            get;
            set;
        }

        /// <summary>The domain to which this permission refers.</summary>
        [JsonProperty("domain")]
        public virtual string Domain
        {
            get;
            set;
        }

        /// <summary>The email address of the user or group to which this permission refers.</summary>
        [JsonProperty("emailAddress")]
        public virtual string EmailAddress
        {
            get;
            set;
        }

        /// <summary>The time at which this permission will expire (RFC 3339 date-time). Expiration times have the
        /// following restrictions: - They can only be set on user and group permissions - The time must be in the
        /// future - The time cannot be more than a year in the future</summary>
        [JsonProperty("expirationTime")]
        public virtual string ExpirationTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Permission.ExpirationTimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? ExpirationTime
        {
            get
            {
                return Utilities.GetDateTimeFromString(ExpirationTimeRaw);
            }
            set
            {
                ExpirationTimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>The ID of this permission. This is a unique identifier for the grantee, and is published in User
        /// resources as permissionId. IDs should be treated as opaque values.</summary>
        [JsonProperty("id")]
        public virtual string Id
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#permission".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>Details of whether the permissions on this shared drive item are inherited or directly on this
        /// item. This is an output-only field which is present only for shared drive items.</summary>
        [JsonProperty("permissionDetails")]
        public virtual IList<PermissionDetailsData> PermissionDetails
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

        /// <summary>The role granted by this permission. While new values may be supported in the future, the following
        /// are currently allowed: - owner - organizer - fileOrganizer - writer - commenter - reader</summary>
        [JsonProperty("role")]
        public virtual string Role
        {
            get;
            set;
        }

        /// <summary>Deprecated - use permissionDetails instead.</summary>
        [JsonProperty("teamDrivePermissionDetails")]
        public virtual IList<TeamDrivePermissionDetailsData> TeamDrivePermissionDetails
        {
            get;
            set;
        }

        /// <summary>The type of the grantee. Valid values are: - user - group - domain - anyone  When creating a
        /// permission, if type is user or group, you must provide an emailAddress for the user or group. When type is
        /// domain, you must provide a domain. There isn't extra information required for a anyone type.</summary>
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
