using Google.Apis.Discovery;
using Google.Apis.Services;
using System.Collections.Generic;

namespace Google.Apis.Drive.v3
{
    /// <summary>The Drive Service.</summary>
    public class DriveService : BaseClientService
    {
        /// <summary>Available OAuth 2.0 scopes for use with the Drive API.</summary>
        public class Scope
        {
            /// <summary>See, edit, create, and delete all of your Google Drive files</summary>
            public static string Drive = "https://www.googleapis.com/auth/drive";

            /// <summary>View and manage its own configuration data in your Google Drive</summary>
            public static string DriveAppdata = "https://www.googleapis.com/auth/drive.appdata";

            /// <summary>View and manage Google Drive files and folders that you have opened or created with this
            /// app</summary>
            public static string DriveFile = "https://www.googleapis.com/auth/drive.file";

            /// <summary>View and manage metadata of files in your Google Drive</summary>
            public static string DriveMetadata = "https://www.googleapis.com/auth/drive.metadata";

            /// <summary>View metadata for files in your Google Drive</summary>
            public static string DriveMetadataReadonly = "https://www.googleapis.com/auth/drive.metadata.readonly";

            /// <summary>View the photos, videos and albums in your Google Photos</summary>
            public static string DrivePhotosReadonly = "https://www.googleapis.com/auth/drive.photos.readonly";

            /// <summary>See and download all your Google Drive files</summary>
            public static string DriveReadonly = "https://www.googleapis.com/auth/drive.readonly";

            /// <summary>Modify your Google Apps Script scripts' behavior</summary>
            public static string DriveScripts = "https://www.googleapis.com/auth/drive.scripts";
        }

        /// <summary>Available OAuth 2.0 scope constants for use with the Drive API.</summary>
        public static class ScopeConstants
        {
            /// <summary>See, edit, create, and delete all of your Google Drive files</summary>
            public const string Drive = "https://www.googleapis.com/auth/drive";

            /// <summary>View and manage its own configuration data in your Google Drive</summary>
            public const string DriveAppdata = "https://www.googleapis.com/auth/drive.appdata";

            /// <summary>View and manage Google Drive files and folders that you have opened or created with this
            /// app</summary>
            public const string DriveFile = "https://www.googleapis.com/auth/drive.file";

            /// <summary>View and manage metadata of files in your Google Drive</summary>
            public const string DriveMetadata = "https://www.googleapis.com/auth/drive.metadata";

            /// <summary>View metadata for files in your Google Drive</summary>
            public const string DriveMetadataReadonly = "https://www.googleapis.com/auth/drive.metadata.readonly";

            /// <summary>View the photos, videos and albums in your Google Photos</summary>
            public const string DrivePhotosReadonly = "https://www.googleapis.com/auth/drive.photos.readonly";

            /// <summary>See and download all your Google Drive files</summary>
            public const string DriveReadonly = "https://www.googleapis.com/auth/drive.readonly";

            /// <summary>Modify your Google Apps Script scripts' behavior</summary>
            public const string DriveScripts = "https://www.googleapis.com/auth/drive.scripts";
        }

        /// <summary>The API version.</summary>
        public const string Version = "v3";

        /// <summary>The discovery version used to generate this service.</summary>
        public static DiscoveryVersion DiscoveryVersionUsed;

        private readonly AboutResource about;

        private readonly ChangesResource changes;

        private readonly ChannelsResource channels;

        private readonly CommentsResource comments;

        private readonly DrivesResource drives;

        private readonly FilesResource files;

        private readonly PermissionsResource permissions;

        private readonly RepliesResource replies;

        private readonly RevisionsResource revisions;

        private readonly TeamdrivesResource teamdrives;

        /// <summary>Gets the service supported features.</summary>
        public override IList<string> Features => new string[0];

        /// <summary>Gets the service name.</summary>
        public override string Name => "drive";

        /// <summary>Gets the service base URI.</summary>
        public override string BaseUri => base.BaseUriOverride ?? "https://www.googleapis.com/drive/v3/";

        /// <summary>Gets the service base path.</summary>
        public override string BasePath => "drive/v3/";

        /// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
        public override string BatchUri => "https://www.googleapis.com/batch/drive/v3";

        /// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
        public override string BatchPath => "batch/drive/v3";

        /// <summary>Gets the About resource.</summary>
        public virtual AboutResource About => about;

        /// <summary>Gets the Changes resource.</summary>
        public virtual ChangesResource Changes => changes;

        /// <summary>Gets the Channels resource.</summary>
        public virtual ChannelsResource Channels => channels;

        /// <summary>Gets the Comments resource.</summary>
        public virtual CommentsResource Comments => comments;

        /// <summary>Gets the Drives resource.</summary>
        public virtual DrivesResource Drives => drives;

        /// <summary>Gets the Files resource.</summary>
        public virtual FilesResource Files => files;

        /// <summary>Gets the Permissions resource.</summary>
        public virtual PermissionsResource Permissions => permissions;

        /// <summary>Gets the Replies resource.</summary>
        public virtual RepliesResource Replies => replies;

        /// <summary>Gets the Revisions resource.</summary>
        public virtual RevisionsResource Revisions => revisions;

        /// <summary>Gets the Teamdrives resource.</summary>
        public virtual TeamdrivesResource Teamdrives => teamdrives;

        /// <summary>Constructs a new service.</summary>
        public DriveService()
            : this(new Initializer())
        {
        }

        /// <summary>Constructs a new service.</summary>
        /// <param name="initializer">The service initializer.</param>
        public DriveService(Initializer initializer)
            : base(initializer)
        {
            about = new AboutResource(this);
            changes = new ChangesResource(this);
            channels = new ChannelsResource(this);
            comments = new CommentsResource(this);
            drives = new DrivesResource(this);
            files = new FilesResource(this);
            permissions = new PermissionsResource(this);
            replies = new RepliesResource(this);
            revisions = new RevisionsResource(this);
            teamdrives = new TeamdrivesResource(this);
        }
    }
}
