using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>The metadata for a file.</summary>
    public class File : IDirectResponseSchema
    {
        /// <summary>Capabilities the current user has on this file. Each capability corresponds to a fine-grained
        /// action that a user may take.</summary>
        public class CapabilitiesData
        {
            /// <summary>Whether the current user can add children to this folder. This is always false when the item is
            /// not a folder.</summary>
            [JsonProperty("canAddChildren")]
            public virtual bool? CanAddChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can add a parent for the item without removing an existing parent in
            /// the same request. Not populated for shared drive files.</summary>
            [JsonProperty("canAddMyDriveParent")]
            public virtual bool? CanAddMyDriveParent
            {
                get;
                set;
            }

            /// <summary>Whether the current user can change the copyRequiresWriterPermission restriction of this
            /// file.</summary>
            [JsonProperty("canChangeCopyRequiresWriterPermission")]
            public virtual bool? CanChangeCopyRequiresWriterPermission
            {
                get;
                set;
            }

            /// <summary>Deprecated</summary>
            [JsonProperty("canChangeViewersCanCopyContent")]
            public virtual bool? CanChangeViewersCanCopyContent
            {
                get;
                set;
            }

            /// <summary>Whether the current user can comment on this file.</summary>
            [JsonProperty("canComment")]
            public virtual bool? CanComment
            {
                get;
                set;
            }

            /// <summary>Whether the current user can copy this file. For an item in a shared drive, whether the current
            /// user can copy non-folder descendants of this item, or this item itself if it is not a folder.</summary>
            [JsonProperty("canCopy")]
            public virtual bool? CanCopy
            {
                get;
                set;
            }

            /// <summary>Whether the current user can delete this file.</summary>
            [JsonProperty("canDelete")]
            public virtual bool? CanDelete
            {
                get;
                set;
            }

            /// <summary>Whether the current user can delete children of this folder. This is false when the item is not
            /// a folder. Only populated for items in shared drives.</summary>
            [JsonProperty("canDeleteChildren")]
            public virtual bool? CanDeleteChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can download this file.</summary>
            [JsonProperty("canDownload")]
            public virtual bool? CanDownload
            {
                get;
                set;
            }

            /// <summary>Whether the current user can edit this file. Other factors may limit the type of changes a user
            /// can make to a file. For example, see canChangeCopyRequiresWriterPermission or
            /// canModifyContent.</summary>
            [JsonProperty("canEdit")]
            public virtual bool? CanEdit
            {
                get;
                set;
            }

            /// <summary>Whether the current user can list the children of this folder. This is always false when the
            /// item is not a folder.</summary>
            [JsonProperty("canListChildren")]
            public virtual bool? CanListChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can modify the content of this file.</summary>
            [JsonProperty("canModifyContent")]
            public virtual bool? CanModifyContent
            {
                get;
                set;
            }

            /// <summary>Whether the current user can move children of this folder outside of the shared drive. This is
            /// false when the item is not a folder. Only populated for items in shared drives.</summary>
            [JsonProperty("canMoveChildrenOutOfDrive")]
            public virtual bool? CanMoveChildrenOutOfDrive
            {
                get;
                set;
            }

            /// <summary>Deprecated - use canMoveChildrenOutOfDrive instead.</summary>
            [JsonProperty("canMoveChildrenOutOfTeamDrive")]
            public virtual bool? CanMoveChildrenOutOfTeamDrive
            {
                get;
                set;
            }

            /// <summary>Whether the current user can move children of this folder within the shared drive. This is
            /// false when the item is not a folder. Only populated for items in shared drives.</summary>
            [JsonProperty("canMoveChildrenWithinDrive")]
            public virtual bool? CanMoveChildrenWithinDrive
            {
                get;
                set;
            }

            /// <summary>Deprecated - use canMoveChildrenWithinDrive instead.</summary>
            [JsonProperty("canMoveChildrenWithinTeamDrive")]
            public virtual bool? CanMoveChildrenWithinTeamDrive
            {
                get;
                set;
            }

            /// <summary>Deprecated - use canMoveItemOutOfDrive instead.</summary>
            [JsonProperty("canMoveItemIntoTeamDrive")]
            public virtual bool? CanMoveItemIntoTeamDrive
            {
                get;
                set;
            }

            /// <summary>Whether the current user can move this item outside of this drive by changing its parent. Note
            /// that a request to change the parent of the item may still fail depending on the new parent that is being
            /// added.</summary>
            [JsonProperty("canMoveItemOutOfDrive")]
            public virtual bool? CanMoveItemOutOfDrive
            {
                get;
                set;
            }

            /// <summary>Deprecated - use canMoveItemOutOfDrive instead.</summary>
            [JsonProperty("canMoveItemOutOfTeamDrive")]
            public virtual bool? CanMoveItemOutOfTeamDrive
            {
                get;
                set;
            }

            /// <summary>Whether the current user can move this item within this shared drive. Note that a request to
            /// change the parent of the item may still fail depending on the new parent that is being added. Only
            /// populated for items in shared drives.</summary>
            [JsonProperty("canMoveItemWithinDrive")]
            public virtual bool? CanMoveItemWithinDrive
            {
                get;
                set;
            }

            /// <summary>Deprecated - use canMoveItemWithinDrive instead.</summary>
            [JsonProperty("canMoveItemWithinTeamDrive")]
            public virtual bool? CanMoveItemWithinTeamDrive
            {
                get;
                set;
            }

            /// <summary>Deprecated - use canMoveItemWithinDrive or canMoveItemOutOfDrive instead.</summary>
            [JsonProperty("canMoveTeamDriveItem")]
            public virtual bool? CanMoveTeamDriveItem
            {
                get;
                set;
            }

            /// <summary>Whether the current user can read the shared drive to which this file belongs. Only populated
            /// for items in shared drives.</summary>
            [JsonProperty("canReadDrive")]
            public virtual bool? CanReadDrive
            {
                get;
                set;
            }

            /// <summary>Whether the current user can read the revisions resource of this file. For a shared drive item,
            /// whether revisions of non-folder descendants of this item, or this item itself if it is not a folder, can
            /// be read.</summary>
            [JsonProperty("canReadRevisions")]
            public virtual bool? CanReadRevisions
            {
                get;
                set;
            }

            /// <summary>Deprecated - use canReadDrive instead.</summary>
            [JsonProperty("canReadTeamDrive")]
            public virtual bool? CanReadTeamDrive
            {
                get;
                set;
            }

            /// <summary>Whether the current user can remove children from this folder. This is always false when the
            /// item is not a folder. For a folder in a shared drive, use canDeleteChildren or canTrashChildren
            /// instead.</summary>
            [JsonProperty("canRemoveChildren")]
            public virtual bool? CanRemoveChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can remove a parent from the item without adding another parent in the
            /// same request. Not populated for shared drive files.</summary>
            [JsonProperty("canRemoveMyDriveParent")]
            public virtual bool? CanRemoveMyDriveParent
            {
                get;
                set;
            }

            /// <summary>Whether the current user can rename this file.</summary>
            [JsonProperty("canRename")]
            public virtual bool? CanRename
            {
                get;
                set;
            }

            /// <summary>Whether the current user can modify the sharing settings for this file.</summary>
            [JsonProperty("canShare")]
            public virtual bool? CanShare
            {
                get;
                set;
            }

            /// <summary>Whether the current user can move this file to trash.</summary>
            [JsonProperty("canTrash")]
            public virtual bool? CanTrash
            {
                get;
                set;
            }

            /// <summary>Whether the current user can trash children of this folder. This is false when the item is not
            /// a folder. Only populated for items in shared drives.</summary>
            [JsonProperty("canTrashChildren")]
            public virtual bool? CanTrashChildren
            {
                get;
                set;
            }

            /// <summary>Whether the current user can restore this file from trash.</summary>
            [JsonProperty("canUntrash")]
            public virtual bool? CanUntrash
            {
                get;
                set;
            }
        }

        /// <summary>Additional information about the content of the file. These fields are never populated in
        /// responses.</summary>
        public class ContentHintsData
        {
            /// <summary>A thumbnail for the file. This will only be used if Google Drive cannot generate a standard
            /// thumbnail.</summary>
            public class ThumbnailData
            {
                /// <summary>The thumbnail data encoded with URL-safe Base64 (RFC 4648 section 5).</summary>
                [JsonProperty("image")]
                public virtual string Image
                {
                    get;
                    set;
                }

                /// <summary>The MIME type of the thumbnail.</summary>
                [JsonProperty("mimeType")]
                public virtual string MimeType
                {
                    get;
                    set;
                }
            }

            /// <summary>Text to be indexed for the file to improve fullText queries. This is limited to 128KB in length
            /// and may contain HTML elements.</summary>
            [JsonProperty("indexableText")]
            public virtual string IndexableText
            {
                get;
                set;
            }

            /// <summary>A thumbnail for the file. This will only be used if Google Drive cannot generate a standard
            /// thumbnail.</summary>
            [JsonProperty("thumbnail")]
            public virtual ThumbnailData Thumbnail
            {
                get;
                set;
            }
        }

        /// <summary>Additional metadata about image media, if available.</summary>
        public class ImageMediaMetadataData
        {
            /// <summary>Geographic location information stored in the image.</summary>
            public class LocationData
            {
                /// <summary>The altitude stored in the image.</summary>
                [JsonProperty("altitude")]
                public virtual double? Altitude
                {
                    get;
                    set;
                }

                /// <summary>The latitude stored in the image.</summary>
                [JsonProperty("latitude")]
                public virtual double? Latitude
                {
                    get;
                    set;
                }

                /// <summary>The longitude stored in the image.</summary>
                [JsonProperty("longitude")]
                public virtual double? Longitude
                {
                    get;
                    set;
                }
            }

            /// <summary>The aperture used to create the photo (f-number).</summary>
            [JsonProperty("aperture")]
            public virtual float? Aperture
            {
                get;
                set;
            }

            /// <summary>The make of the camera used to create the photo.</summary>
            [JsonProperty("cameraMake")]
            public virtual string CameraMake
            {
                get;
                set;
            }

            /// <summary>The model of the camera used to create the photo.</summary>
            [JsonProperty("cameraModel")]
            public virtual string CameraModel
            {
                get;
                set;
            }

            /// <summary>The color space of the photo.</summary>
            [JsonProperty("colorSpace")]
            public virtual string ColorSpace
            {
                get;
                set;
            }

            /// <summary>The exposure bias of the photo (APEX value).</summary>
            [JsonProperty("exposureBias")]
            public virtual float? ExposureBias
            {
                get;
                set;
            }

            /// <summary>The exposure mode used to create the photo.</summary>
            [JsonProperty("exposureMode")]
            public virtual string ExposureMode
            {
                get;
                set;
            }

            /// <summary>The length of the exposure, in seconds.</summary>
            [JsonProperty("exposureTime")]
            public virtual float? ExposureTime
            {
                get;
                set;
            }

            /// <summary>Whether a flash was used to create the photo.</summary>
            [JsonProperty("flashUsed")]
            public virtual bool? FlashUsed
            {
                get;
                set;
            }

            /// <summary>The focal length used to create the photo, in millimeters.</summary>
            [JsonProperty("focalLength")]
            public virtual float? FocalLength
            {
                get;
                set;
            }

            /// <summary>The height of the image in pixels.</summary>
            [JsonProperty("height")]
            public virtual int? Height
            {
                get;
                set;
            }

            /// <summary>The ISO speed used to create the photo.</summary>
            [JsonProperty("isoSpeed")]
            public virtual int? IsoSpeed
            {
                get;
                set;
            }

            /// <summary>The lens used to create the photo.</summary>
            [JsonProperty("lens")]
            public virtual string Lens
            {
                get;
                set;
            }

            /// <summary>Geographic location information stored in the image.</summary>
            [JsonProperty("location")]
            public virtual LocationData Location
            {
                get;
                set;
            }

            /// <summary>The smallest f-number of the lens at the focal length used to create the photo (APEX
            /// value).</summary>
            [JsonProperty("maxApertureValue")]
            public virtual float? MaxApertureValue
            {
                get;
                set;
            }

            /// <summary>The metering mode used to create the photo.</summary>
            [JsonProperty("meteringMode")]
            public virtual string MeteringMode
            {
                get;
                set;
            }

            /// <summary>The rotation in clockwise degrees from the image's original orientation.</summary>
            [JsonProperty("rotation")]
            public virtual int? Rotation
            {
                get;
                set;
            }

            /// <summary>The type of sensor used to create the photo.</summary>
            [JsonProperty("sensor")]
            public virtual string Sensor
            {
                get;
                set;
            }

            /// <summary>The distance to the subject of the photo, in meters.</summary>
            [JsonProperty("subjectDistance")]
            public virtual int? SubjectDistance
            {
                get;
                set;
            }

            /// <summary>The date and time the photo was taken (EXIF DateTime).</summary>
            [JsonProperty("time")]
            public virtual string Time
            {
                get;
                set;
            }

            /// <summary>The white balance mode used to create the photo.</summary>
            [JsonProperty("whiteBalance")]
            public virtual string WhiteBalance
            {
                get;
                set;
            }

            /// <summary>The width of the image in pixels.</summary>
            [JsonProperty("width")]
            public virtual int? Width
            {
                get;
                set;
            }
        }

        /// <summary>Shortcut file details. Only populated for shortcut files, which have the mimeType field set to
        /// application/vnd.google-apps.shortcut.</summary>
        public class ShortcutDetailsData
        {
            /// <summary>The ID of the file that this shortcut points to.</summary>
            [JsonProperty("targetId")]
            public virtual string TargetId
            {
                get;
                set;
            }

            /// <summary>The MIME type of the file that this shortcut points to. The value of this field is a snapshot
            /// of the target's MIME type, captured when the shortcut is created.</summary>
            [JsonProperty("targetMimeType")]
            public virtual string TargetMimeType
            {
                get;
                set;
            }
        }

        /// <summary>Additional metadata about video media. This may not be available immediately upon upload.</summary>
        public class VideoMediaMetadataData
        {
            /// <summary>The duration of the video in milliseconds.</summary>
            [JsonProperty("durationMillis")]
            public virtual long? DurationMillis
            {
                get;
                set;
            }

            /// <summary>The height of the video in pixels.</summary>
            [JsonProperty("height")]
            public virtual int? Height
            {
                get;
                set;
            }

            /// <summary>The width of the video in pixels.</summary>
            [JsonProperty("width")]
            public virtual int? Width
            {
                get;
                set;
            }
        }

        /// <summary>A collection of arbitrary key-value pairs which are private to the requesting app. Entries with
        /// null values are cleared in update and copy requests.</summary>
        [JsonProperty("appProperties")]
        public virtual IDictionary<string, string> AppProperties
        {
            get;
            set;
        }

        /// <summary>Capabilities the current user has on this file. Each capability corresponds to a fine-grained
        /// action that a user may take.</summary>
        [JsonProperty("capabilities")]
        public virtual CapabilitiesData Capabilities
        {
            get;
            set;
        }

        /// <summary>Additional information about the content of the file. These fields are never populated in
        /// responses.</summary>
        [JsonProperty("contentHints")]
        public virtual ContentHintsData ContentHints
        {
            get;
            set;
        }

        /// <summary>Whether the options to copy, print, or download this file, should be disabled for readers and
        /// commenters.</summary>
        [JsonProperty("copyRequiresWriterPermission")]
        public virtual bool? CopyRequiresWriterPermission
        {
            get;
            set;
        }

        /// <summary>The time at which the file was created (RFC 3339 date-time).</summary>
        [JsonProperty("createdTime")]
        public virtual string CreatedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.File.CreatedTimeRaw" />.</summary>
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

        /// <summary>A short description of the file.</summary>
        [JsonProperty("description")]
        public virtual string Description
        {
            get;
            set;
        }

        /// <summary>ID of the shared drive the file resides in. Only populated for items in shared drives.</summary>
        [JsonProperty("driveId")]
        public virtual string DriveId
        {
            get;
            set;
        }

        /// <summary>Whether the file has been explicitly trashed, as opposed to recursively trashed from a parent
        /// folder.</summary>
        [JsonProperty("explicitlyTrashed")]
        public virtual bool? ExplicitlyTrashed
        {
            get;
            set;
        }

        /// <summary>Links for exporting Google Docs to specific formats.</summary>
        [JsonProperty("exportLinks")]
        public virtual IDictionary<string, string> ExportLinks
        {
            get;
            set;
        }

        /// <summary>The final component of fullFileExtension. This is only available for files with binary content in
        /// Google Drive.</summary>
        [JsonProperty("fileExtension")]
        public virtual string FileExtension
        {
            get;
            set;
        }

        /// <summary>The color for a folder as an RGB hex string. The supported colors are published in the
        /// folderColorPalette field of the About resource. If an unsupported color is specified, the closest color in
        /// the palette will be used instead.</summary>
        [JsonProperty("folderColorRgb")]
        public virtual string FolderColorRgb
        {
            get;
            set;
        }

        /// <summary>The full file extension extracted from the name field. May contain multiple concatenated
        /// extensions, such as "tar.gz". This is only available for files with binary content in Google Drive. This is
        /// automatically updated when the name field changes, however it is not cleared if the new name does not
        /// contain a valid extension.</summary>
        [JsonProperty("fullFileExtension")]
        public virtual string FullFileExtension
        {
            get;
            set;
        }

        /// <summary>Whether there are permissions directly on this file. This field is only populated for items in
        /// shared drives.</summary>
        [JsonProperty("hasAugmentedPermissions")]
        public virtual bool? HasAugmentedPermissions
        {
            get;
            set;
        }

        /// <summary>Whether this file has a thumbnail. This does not indicate whether the requesting app has access to
        /// the thumbnail. To check access, look for the presence of the thumbnailLink field.</summary>
        [JsonProperty("hasThumbnail")]
        public virtual bool? HasThumbnail
        {
            get;
            set;
        }

        /// <summary>The ID of the file's head revision. This is currently only available for files with binary content
        /// in Google Drive.</summary>
        [JsonProperty("headRevisionId")]
        public virtual string HeadRevisionId
        {
            get;
            set;
        }

        /// <summary>A static, unauthenticated link to the file's icon.</summary>
        [JsonProperty("iconLink")]
        public virtual string IconLink
        {
            get;
            set;
        }

        /// <summary>The ID of the file.</summary>
        [JsonProperty("id")]
        public virtual string Id
        {
            get;
            set;
        }

        /// <summary>Additional metadata about image media, if available.</summary>
        [JsonProperty("imageMediaMetadata")]
        public virtual ImageMediaMetadataData ImageMediaMetadata
        {
            get;
            set;
        }

        /// <summary>Whether the file was created or opened by the requesting app.</summary>
        [JsonProperty("isAppAuthorized")]
        public virtual bool? IsAppAuthorized
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#file".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>The last user to modify the file.</summary>
        [JsonProperty("lastModifyingUser")]
        public virtual User LastModifyingUser
        {
            get;
            set;
        }

        /// <summary>The MD5 checksum for the content of the file. This is only applicable to files with binary content
        /// in Google Drive.</summary>
        [JsonProperty("md5Checksum")]
        public virtual string Md5Checksum
        {
            get;
            set;
        }

        /// <summary>The MIME type of the file. Google Drive will attempt to automatically detect an appropriate value
        /// from uploaded content if no value is provided. The value cannot be changed unless a new revision is
        /// uploaded. If a file is created with a Google Doc MIME type, the uploaded content will be imported if
        /// possible. The supported import formats are published in the About resource.</summary>
        [JsonProperty("mimeType")]
        public virtual string MimeType
        {
            get;
            set;
        }

        /// <summary>Whether the file has been modified by this user.</summary>
        [JsonProperty("modifiedByMe")]
        public virtual bool? ModifiedByMe
        {
            get;
            set;
        }

        /// <summary>The last time the file was modified by the user (RFC 3339 date-time).</summary>
        [JsonProperty("modifiedByMeTime")]
        public virtual string ModifiedByMeTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.File.ModifiedByMeTimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? ModifiedByMeTime
        {
            get
            {
                return Utilities.GetDateTimeFromString(ModifiedByMeTimeRaw);
            }
            set
            {
                ModifiedByMeTimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>The last time the file was modified by anyone (RFC 3339 date-time). Note that setting modifiedTime
        /// will also update modifiedByMeTime for the user.</summary>
        [JsonProperty("modifiedTime")]
        public virtual string ModifiedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.File.ModifiedTimeRaw" />.</summary>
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

        /// <summary>The name of the file. This is not necessarily unique within a folder. Note that for immutable items
        /// such as the top level folders of shared drives, My Drive root folder, and Application Data folder the name
        /// is constant.</summary>
        [JsonProperty("name")]
        public virtual string Name
        {
            get;
            set;
        }

        /// <summary>The original filename of the uploaded content if available, or else the original value of the name
        /// field. This is only available for files with binary content in Google Drive.</summary>
        [JsonProperty("originalFilename")]
        public virtual string OriginalFilename
        {
            get;
            set;
        }

        /// <summary>Whether the user owns the file. Not populated for items in shared drives.</summary>
        [JsonProperty("ownedByMe")]
        public virtual bool? OwnedByMe
        {
            get;
            set;
        }

        /// <summary>The owners of the file. Currently, only certain legacy files may have more than one owner. Not
        /// populated for items in shared drives.</summary>
        [JsonProperty("owners")]
        public virtual IList<User> Owners
        {
            get;
            set;
        }

        /// <summary>The IDs of the parent folders which contain the file. If not specified as part of a create request,
        /// the file will be placed directly in the user's My Drive folder. If not specified as part of a copy request,
        /// the file will inherit any discoverable parents of the source file. Update requests must use the addParents
        /// and removeParents parameters to modify the parents list.</summary>
        [JsonProperty("parents")]
        public virtual IList<string> Parents
        {
            get;
            set;
        }

        /// <summary>List of permission IDs for users with access to this file.</summary>
        [JsonProperty("permissionIds")]
        public virtual IList<string> PermissionIds
        {
            get;
            set;
        }

        /// <summary>The full list of permissions for the file. This is only available if the requesting user can share
        /// the file. Not populated for items in shared drives.</summary>
        [JsonProperty("permissions")]
        public virtual IList<Permission> Permissions
        {
            get;
            set;
        }

        /// <summary>A collection of arbitrary key-value pairs which are visible to all apps. Entries with null values
        /// are cleared in update and copy requests.</summary>
        [JsonProperty("properties")]
        public virtual IDictionary<string, string> Properties
        {
            get;
            set;
        }

        /// <summary>The number of storage quota bytes used by the file. This includes the head revision as well as
        /// previous revisions with keepForever enabled.</summary>
        [JsonProperty("quotaBytesUsed")]
        public virtual long? QuotaBytesUsed
        {
            get;
            set;
        }

        /// <summary>Whether the file has been shared. Not populated for items in shared drives.</summary>
        [JsonProperty("shared")]
        public virtual bool? Shared
        {
            get;
            set;
        }

        /// <summary>The time at which the file was shared with the user, if applicable (RFC 3339 date-time).</summary>
        [JsonProperty("sharedWithMeTime")]
        public virtual string SharedWithMeTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.File.SharedWithMeTimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? SharedWithMeTime
        {
            get
            {
                return Utilities.GetDateTimeFromString(SharedWithMeTimeRaw);
            }
            set
            {
                SharedWithMeTimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>The user who shared the file with the requesting user, if applicable.</summary>
        [JsonProperty("sharingUser")]
        public virtual User SharingUser
        {
            get;
            set;
        }

        /// <summary>Shortcut file details. Only populated for shortcut files, which have the mimeType field set to
        /// application/vnd.google-apps.shortcut.</summary>
        [JsonProperty("shortcutDetails")]
        public virtual ShortcutDetailsData ShortcutDetails
        {
            get;
            set;
        }

        /// <summary>The size of the file's content in bytes. This is only applicable to files with binary content in
        /// Google Drive.</summary>
        [JsonProperty("size")]
        public virtual long? Size
        {
            get;
            set;
        }

        /// <summary>The list of spaces which contain the file. The currently supported values are 'drive',
        /// 'appDataFolder' and 'photos'.</summary>
        [JsonProperty("spaces")]
        public virtual IList<string> Spaces
        {
            get;
            set;
        }

        /// <summary>Whether the user has starred the file.</summary>
        [JsonProperty("starred")]
        public virtual bool? Starred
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

        /// <summary>A short-lived link to the file's thumbnail, if available. Typically lasts on the order of hours.
        /// Only populated when the requesting app can access the file's content.</summary>
        [JsonProperty("thumbnailLink")]
        public virtual string ThumbnailLink
        {
            get;
            set;
        }

        /// <summary>The thumbnail version for use in thumbnail cache invalidation.</summary>
        [JsonProperty("thumbnailVersion")]
        public virtual long? ThumbnailVersion
        {
            get;
            set;
        }

        /// <summary>Whether the file has been trashed, either explicitly or from a trashed parent folder. Only the
        /// owner may trash a file, and other users cannot see files in the owner's trash.</summary>
        [JsonProperty("trashed")]
        public virtual bool? Trashed
        {
            get;
            set;
        }

        /// <summary>The time that the item was trashed (RFC 3339 date-time). Only populated for items in shared
        /// drives.</summary>
        [JsonProperty("trashedTime")]
        public virtual string TrashedTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.File.TrashedTimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? TrashedTime
        {
            get
            {
                return Utilities.GetDateTimeFromString(TrashedTimeRaw);
            }
            set
            {
                TrashedTimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>If the file has been explicitly trashed, the user who trashed it. Only populated for items in
        /// shared drives.</summary>
        [JsonProperty("trashingUser")]
        public virtual User TrashingUser
        {
            get;
            set;
        }

        /// <summary>A monotonically increasing version number for the file. This reflects every change made to the file
        /// on the server, even those not visible to the user.</summary>
        [JsonProperty("version")]
        public virtual long? Version
        {
            get;
            set;
        }

        /// <summary>Additional metadata about video media. This may not be available immediately upon upload.</summary>
        [JsonProperty("videoMediaMetadata")]
        public virtual VideoMediaMetadataData VideoMediaMetadata
        {
            get;
            set;
        }

        /// <summary>Whether the file has been viewed by this user.</summary>
        [JsonProperty("viewedByMe")]
        public virtual bool? ViewedByMe
        {
            get;
            set;
        }

        /// <summary>The last time the file was viewed by the user (RFC 3339 date-time).</summary>
        [JsonProperty("viewedByMeTime")]
        public virtual string ViewedByMeTimeRaw
        {
            get;
            set;
        }

        /// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Drive.v3.Data.File.ViewedByMeTimeRaw" />.</summary>
        [JsonIgnore]
        public virtual DateTime? ViewedByMeTime
        {
            get
            {
                return Utilities.GetDateTimeFromString(ViewedByMeTimeRaw);
            }
            set
            {
                ViewedByMeTimeRaw = Utilities.GetStringFromDateTime(value);
            }
        }

        /// <summary>Deprecated - use copyRequiresWriterPermission instead.</summary>
        [JsonProperty("viewersCanCopyContent")]
        public virtual bool? ViewersCanCopyContent
        {
            get;
            set;
        }

        /// <summary>A link for downloading the content of the file in a browser. This is only available for files with
        /// binary content in Google Drive.</summary>
        [JsonProperty("webContentLink")]
        public virtual string WebContentLink
        {
            get;
            set;
        }

        /// <summary>A link for opening the file in a relevant Google editor or viewer in a browser.</summary>
        [JsonProperty("webViewLink")]
        public virtual string WebViewLink
        {
            get;
            set;
        }

        /// <summary>Whether users with only writer permission can modify the file's permissions. Not populated for
        /// items in shared drives.</summary>
        [JsonProperty("writersCanShare")]
        public virtual bool? WritersCanShare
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
