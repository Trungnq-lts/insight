using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>Representation of a shared drive.</summary>
    public class Drive : IDirectResponseSchema
    {
        /// <summary>An image file and cropping parameters from which a background image for this shared drive is set.
        /// This is a write only field; it can only be set on drive.drives.update requests that don't set themeId. When
        /// specified, all fields of the backgroundImageFile must be set.</summary>
        public class BackgroundImageFileData
        {
            /// <summary>The ID of an image file in Google Drive to use for the background image.</summary>
            [JsonProperty("id")]
            public virtual string Id
            {
                get;
                set;
            }

            /// <summary>The width of the cropped image in the closed range of 0 to 1. This value represents the width
            /// of the cropped image divided by the width of the entire image. The height is computed by applying a
            /// width to height aspect ratio of 80 to 9. The resulting image must be at least 1280 pixels wide and 144
            /// pixels high.</summary>
            [JsonProperty("width")]
            public virtual float? Width
            {
                get;
                set;
            }

            /// <summary>The X coordinate of the upper left corner of the cropping area in the background image. This is
            /// a value in the closed range of 0 to 1. This value represents the horizontal distance from the left side
            /// of the entire image to the left side of the cropping area divided by the width of the entire
            /// image.</summary>
            [JsonProperty("xCoordinate")]
            public virtual float? XCoordinate
            {
                get;
                set;
            }

            /// <summary>The Y coordinate of the upper left corner of the cropping area in the background image. This is
            /// a value in the closed range of 0 to 1. This value represents the vertical distance from the top side of
            /// the entire image to the top side of the cropping area divided by the height of the entire
            /// image.</summary>
            [JsonProperty("yCoordinate")]
            public virtual float? YCoordinate
            {
                get;
                set;
            }
        }

        /// <summary>Capabilities the current user has on this shared drive.</summary>
        public class CapabilitiesData
        {
            /// <summary>Whether the current user can add children to folders in this shared drive.</summary>
            [JsonProperty("canAddChildren")]
            public virtual bool? CanAddChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can change the copyRequiresWriterPermission restriction of this shared
            /// drive.</summary>
            [JsonProperty("canChangeCopyRequiresWriterPermissionRestriction")]
            public virtual bool? CanChangeCopyRequiresWriterPermissionRestriction
            {
                get;
                set;
            }

            /// <summary>Whether the current user can change the domainUsersOnly restriction of this shared
            /// drive.</summary>
            [JsonProperty("canChangeDomainUsersOnlyRestriction")]
            public virtual bool? CanChangeDomainUsersOnlyRestriction
            {
                get;
                set;
            }

            /// <summary>Whether the current user can change the background of this shared drive.</summary>
            [JsonProperty("canChangeDriveBackground")]
            public virtual bool? CanChangeDriveBackground
            {
                get;
                set;
            }

            /// <summary>Whether the current user can change the driveMembersOnly restriction of this shared
            /// drive.</summary>
            [JsonProperty("canChangeDriveMembersOnlyRestriction")]
            public virtual bool? CanChangeDriveMembersOnlyRestriction
            {
                get;
                set;
            }

            /// <summary>Whether the current user can comment on files in this shared drive.</summary>
            [JsonProperty("canComment")]
            public virtual bool? CanComment
            {
                get;
                set;
            }

            /// <summary>Whether the current user can copy files in this shared drive.</summary>
            [JsonProperty("canCopy")]
            public virtual bool? CanCopy
            {
                get;
                set;
            }

            /// <summary>Whether the current user can delete children from folders in this shared drive.</summary>
            [JsonProperty("canDeleteChildren")]
            public virtual bool? CanDeleteChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can delete this shared drive. Attempting to delete the shared drive
            /// may still fail if there are untrashed items inside the shared drive.</summary>
            [JsonProperty("canDeleteDrive")]
            public virtual bool? CanDeleteDrive
            {
                get;
                set;
            }

            /// <summary>Whether the current user can download files in this shared drive.</summary>
            [JsonProperty("canDownload")]
            public virtual bool? CanDownload
            {
                get;
                set;
            }

            /// <summary>Whether the current user can edit files in this shared drive</summary>
            [JsonProperty("canEdit")]
            public virtual bool? CanEdit
            {
                get;
                set;
            }

            /// <summary>Whether the current user can list the children of folders in this shared drive.</summary>
            [JsonProperty("canListChildren")]
            public virtual bool? CanListChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can add members to this shared drive or remove them or change their
            /// role.</summary>
            [JsonProperty("canManageMembers")]
            public virtual bool? CanManageMembers
            {
                get;
                set;
            }

            /// <summary>Whether the current user can read the revisions resource of files in this shared
            /// drive.</summary>
            [JsonProperty("canReadRevisions")]
            public virtual bool? CanReadRevisions
            {
                get;
                set;
            }

            /// <summary>Whether the current user can rename files or folders in this shared drive.</summary>
            [JsonProperty("canRename")]
            public virtual bool? CanRename
            {
                get;
                set;
            }

            /// <summary>Whether the current user can rename this shared drive.</summary>
            [JsonProperty("canRenameDrive")]
            public virtual bool? CanRenameDrive
            {
                get;
                set;
            }

            /// <summary>Whether the current user can share files or folders in this shared drive.</summary>
            [JsonProperty("canShare")]
            public virtual bool? CanShare
            {
                get;
                set;
            }

            /// <summary>Whether the current user can trash children from folders in this shared drive.</summary>
            [JsonProperty("canTrashChildren")]
            public virtual bool? CanTrashChildren
            {
                get;
                set;
            }
        }

        /// <summary>A set of restrictions that apply to this shared drive or items inside this shared drive.</summary>
        public class RestrictionsData
        {
            /// <summary>Whether administrative privileges on this shared drive are required to modify
            /// restrictions.</summary>
            [JsonProperty("adminManagedRestrictions")]
            public virtual bool? AdminManagedRestrictions
            {
                get;
                set;
            }

            /// <summary>Whether the options to copy, print, or download files inside this shared drive, should be
            /// disabled for readers and commenters. When this restriction is set to true, it will override the
            /// similarly named field to true for any file inside this shared drive.</summary>
            [JsonProperty("copyRequiresWriterPermission")]
            public virtual bool? CopyRequiresWriterPermission
            {
                get;
                set;
            }

            /// <summary>Whether access to this shared drive and items inside this shared drive is restricted to users
            /// of the domain to which this shared drive belongs. This restriction may be overridden by other sharing
            /// policies controlled outside of this shared drive.</summary>
            [JsonProperty("domainUsersOnly")]
            public virtual bool? DomainUsersOnly
            {
                get;
                set;
            }

            /// <summary>Whether access to items inside this shared drive is restricted to its members.</summary>
            [JsonProperty("driveMembersOnly")]
            public virtual bool? DriveMembersOnly
            {
                get;
                set;
            }
        }

        /// <summary>An image file and cropping parameters from which a background image for this shared drive is set.
        /// This is a write only field; it can only be set on drive.drives.update requests that don't set themeId. When
        /// specified, all fields of the backgroundImageFile must be set.</summary>
        [JsonProperty("backgroundImageFile")]
        public virtual BackgroundImageFileData BackgroundImageFile
        {
            get;
            set;
        }

        /// <summary>A short-lived link to this shared drive's background image.</summary>
        [JsonProperty("backgroundImageLink")]
        public virtual string BackgroundImageLink
        {
            get;
            set;
        }

        /// <summary>Capabilities the current user has on this shared drive.</summary>
        [JsonProperty("capabilities")]
        public virtual CapabilitiesData Capabilities
        {
            get;
            set;
        }

        /// <summary>The color of this shared drive as an RGB hex string. It can only be set on a drive.drives.update
        /// request that does not set themeId.</summary>
        [JsonProperty("colorRgb")]
        public virtual string ColorRgb
        {
            get;
            set;
        }

        /// <summary>The time at which the shared drive was created (RFC 3339 date-time).</summary>
        [JsonProperty("createdTime")]
        public virtual string CreatedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.Drive.CreatedTimeRaw" />.</summary>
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

        /// <summary>Whether the shared drive is hidden from default view.</summary>
        [JsonProperty("hidden")]
        public virtual bool? Hidden
        {
            get;
            set;
        }

        /// <summary>The ID of this shared drive which is also the ID of the top level folder of this shared
        /// drive.</summary>
        [JsonProperty("id")]
        public virtual string Id
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#drive".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The name of this shared drive.</summary>
        [JsonProperty("name")]
        public virtual string Name
        {
            get;
            set;
        }

        /// <summary>A set of restrictions that apply to this shared drive or items inside this shared drive.</summary>
        [JsonProperty("restrictions")]
        public virtual RestrictionsData Restrictions
        {
            get;
            set;
        }

        /// <summary>The ID of the theme from which the background image and color will be set. The set of possible
        /// driveThemes can be retrieved from a drive.about.get response. When not specified on a drive.drives.create
        /// request, a random theme is chosen from which the background image and color are set. This is a write-only
        /// field; it can only be set on requests that don't set colorRgb or backgroundImageFile.</summary>
        [JsonProperty("themeId")]
        public virtual string ThemeId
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
