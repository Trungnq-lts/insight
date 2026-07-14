using Google.Apis.Requests;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3.Data
{
    /// <summary>Information about the user, the user's Drive, and system capabilities.</summary>
    public class About : IDirectResponseSchema
    {
        public class DriveThemesData
        {
            /// <summary>A link to this theme's background image.</summary>
            [JsonProperty("backgroundImageLink")]
            public virtual string BackgroundImageLink
            {
                get;
                set;
            }

            /// <summary>The color of this theme as an RGB hex string.</summary>
            [JsonProperty("colorRgb")]
            public virtual string ColorRgb
            {
                get;
                set;
            }

            /// <summary>The ID of the theme.</summary>
            [JsonProperty("id")]
            public virtual string Id
            {
                get;
                set;
            }
        }

        /// <summary>The user's storage quota limits and usage. All fields are measured in bytes.</summary>
        public class StorageQuotaData
        {
            /// <summary>The usage limit, if applicable. This will not be present if the user has unlimited
            /// storage.</summary>
            [JsonProperty("limit")]
            public virtual long? Limit
            {
                get;
                set;
            }

            /// <summary>The total usage across all services.</summary>
            [JsonProperty("usage")]
            public virtual long? Usage
            {
                get;
                set;
            }

            /// <summary>The usage by all files in Google Drive.</summary>
            [JsonProperty("usageInDrive")]
            public virtual long? UsageInDrive
            {
                get;
                set;
            }

            /// <summary>The usage by trashed files in Google Drive.</summary>
            [JsonProperty("usageInDriveTrash")]
            public virtual long? UsageInDriveTrash
            {
                get;
                set;
            }
        }

        public class TeamDriveThemesData
        {
            /// <summary>Deprecated - use driveThemes/backgroundImageLink instead.</summary>
            [JsonProperty("backgroundImageLink")]
            public virtual string BackgroundImageLink
            {
                get;
                set;
            }

            /// <summary>Deprecated - use driveThemes/colorRgb instead.</summary>
            [JsonProperty("colorRgb")]
            public virtual string ColorRgb
            {
                get;
                set;
            }

            /// <summary>Deprecated - use driveThemes/id instead.</summary>
            [JsonProperty("id")]
            public virtual string Id
            {
                get;
                set;
            }
        }

        /// <summary>Whether the user has installed the requesting app.</summary>
        [JsonProperty("appInstalled")]
        public virtual bool? AppInstalled
        {
            get;
            set;
        }

        /// <summary>Whether the user can create shared drives.</summary>
        [JsonProperty("canCreateDrives")]
        public virtual bool? CanCreateDrives
        {
            get;
            set;
        }

        /// <summary>Deprecated - use canCreateDrives instead.</summary>
        [JsonProperty("canCreateTeamDrives")]
        public virtual bool? CanCreateTeamDrives
        {
            get;
            set;
        }

        /// <summary>A list of themes that are supported for shared drives.</summary>
        [JsonProperty("driveThemes")]
        public virtual IList<DriveThemesData> DriveThemes
        {
            get;
            set;
        }

        /// <summary>A map of source MIME type to possible targets for all supported exports.</summary>
        [JsonProperty("exportFormats")]
        public virtual IDictionary<string, IList<string>> ExportFormats
        {
            get;
            set;
        }

        /// <summary>The currently supported folder colors as RGB hex strings.</summary>
        [JsonProperty("folderColorPalette")]
        public virtual IList<string> FolderColorPalette
        {
            get;
            set;
        }

        /// <summary>A map of source MIME type to possible targets for all supported imports.</summary>
        [JsonProperty("importFormats")]
        public virtual IDictionary<string, IList<string>> ImportFormats
        {
            get;
            set;
        }

        /// <summary>Identifies what kind of resource this is. Value: the fixed string "drive#about".</summary>
        [JsonProperty("kind")]
        public virtual string Kind
        {
            get;
            set;
        }

        /// <summary>A map of maximum import sizes by MIME type, in bytes.</summary>
        [JsonProperty("maxImportSizes")]
        public virtual IDictionary<string, long?> MaxImportSizes
        {
            get;
            set;
        }

        /// <summary>The maximum upload size in bytes.</summary>
        [JsonProperty("maxUploadSize")]
        public virtual long? MaxUploadSize
        {
            get;
            set;
        }

        /// <summary>The user's storage quota limits and usage. All fields are measured in bytes.</summary>
        [JsonProperty("storageQuota")]
        public virtual StorageQuotaData StorageQuota
        {
            get;
            set;
        }

        /// <summary>Deprecated - use driveThemes instead.</summary>
        [JsonProperty("teamDriveThemes")]
        public virtual IList<TeamDriveThemesData> TeamDriveThemes
        {
            get;
            set;
        }

        /// <summary>The authenticated user.</summary>
        [JsonProperty("user")]
        public virtual User User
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
