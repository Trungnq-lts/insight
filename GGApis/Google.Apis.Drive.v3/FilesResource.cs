using Google.Apis.Discovery;
using Google.Apis.Download;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Upload;
using Google.Apis.Util;
using System.IO;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "files" collection of methods.</summary>
    public class FilesResource
    {
        /// <summary>Creates a copy of a file and applies any requested updates with patch semantics.</summary>
        public class CopyRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.File>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>Set to true to opt in to API behavior that aims for all items to have exactly one parent. This
            /// parameter will only take effect if the item is not in a shared drive. Requests that specify more than
            /// one parent will fail.</summary>
            /// [default: false]
            [RequestParameter("enforceSingleParent", RequestParameterType.Query)]
            public virtual bool? EnforceSingleParent
            {
                get;
                set;
            }

            /// <summary>Whether to ignore the domain's default visibility settings for the created file. Domain
            /// administrators can choose to make all uploaded files visible to the domain by default; this parameter
            /// bypasses that behavior for the request. Permissions are still inherited from parent folders.</summary>
            /// [default: false]
            [RequestParameter("ignoreDefaultVisibility", RequestParameterType.Query)]
            public virtual bool? IgnoreDefaultVisibility
            {
                get;
                set;
            }

            /// <summary>Whether to set the 'keepForever' field in the new head revision. This is only applicable to
            /// files with binary content in Google Drive. Only 200 revisions for the file can be kept forever. If the
            /// limit is reached, try deleting pinned revisions.</summary>
            /// [default: false]
            [RequestParameter("keepRevisionForever", RequestParameterType.Query)]
            public virtual bool? KeepRevisionForever
            {
                get;
                set;
            }

            /// <summary>A language hint for OCR processing during image import (ISO 639-1 code).</summary>
            [RequestParameter("ocrLanguage", RequestParameterType.Query)]
            public virtual string OcrLanguage
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Google.Apis.Drive.v3.Data.File Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "copy";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/copy";

            /// <summary>Constructs a new Copy request.</summary>
            public CopyRequest(IClientService service, Google.Apis.Drive.v3.Data.File body, string fileId)
                : base(service)
            {
                FileId = fileId;
                Body = body;
                InitParameters();
            }

            /// <summary>Returns the body of the request.</summary>
            protected override object GetBody()
            {
                return Body;
            }

            /// <summary>Initializes Copy parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("fileId", new Parameter
                {
                    Name = "fileId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("enforceSingleParent", new Parameter
                {
                    Name = "enforceSingleParent",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("ignoreDefaultVisibility", new Parameter
                {
                    Name = "ignoreDefaultVisibility",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("keepRevisionForever", new Parameter
                {
                    Name = "keepRevisionForever",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("ocrLanguage", new Parameter
                {
                    Name = "ocrLanguage",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("supportsAllDrives", new Parameter
                {
                    Name = "supportsAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsTeamDrives", new Parameter
                {
                    Name = "supportsTeamDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        /// <summary>Creates a new file.</summary>
        public class CreateRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.File>
        {
            /// <summary>Set to true to opt in to API behavior that aims for all items to have exactly one parent. This
            /// parameter will only take effect if the item is not in a shared drive. Requests that specify more than
            /// one parent will fail.</summary>
            /// [default: false]
            [RequestParameter("enforceSingleParent", RequestParameterType.Query)]
            public virtual bool? EnforceSingleParent
            {
                get;
                set;
            }

            /// <summary>Whether to ignore the domain's default visibility settings for the created file. Domain
            /// administrators can choose to make all uploaded files visible to the domain by default; this parameter
            /// bypasses that behavior for the request. Permissions are still inherited from parent folders.</summary>
            /// [default: false]
            [RequestParameter("ignoreDefaultVisibility", RequestParameterType.Query)]
            public virtual bool? IgnoreDefaultVisibility
            {
                get;
                set;
            }

            /// <summary>Whether to set the 'keepForever' field in the new head revision. This is only applicable to
            /// files with binary content in Google Drive. Only 200 revisions for the file can be kept forever. If the
            /// limit is reached, try deleting pinned revisions.</summary>
            /// [default: false]
            [RequestParameter("keepRevisionForever", RequestParameterType.Query)]
            public virtual bool? KeepRevisionForever
            {
                get;
                set;
            }

            /// <summary>A language hint for OCR processing during image import (ISO 639-1 code).</summary>
            [RequestParameter("ocrLanguage", RequestParameterType.Query)]
            public virtual string OcrLanguage
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Whether to use the uploaded content as indexable text.</summary>
            /// [default: false]
            [RequestParameter("useContentAsIndexableText", RequestParameterType.Query)]
            public virtual bool? UseContentAsIndexableText
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Google.Apis.Drive.v3.Data.File Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "create";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files";

            /// <summary>Constructs a new Create request.</summary>
            public CreateRequest(IClientService service, Google.Apis.Drive.v3.Data.File body)
                : base(service)
            {
                Body = body;
                InitParameters();
            }

            /// <summary>Returns the body of the request.</summary>
            protected override object GetBody()
            {
                return Body;
            }

            /// <summary>Initializes Create parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("enforceSingleParent", new Parameter
                {
                    Name = "enforceSingleParent",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("ignoreDefaultVisibility", new Parameter
                {
                    Name = "ignoreDefaultVisibility",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("keepRevisionForever", new Parameter
                {
                    Name = "keepRevisionForever",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("ocrLanguage", new Parameter
                {
                    Name = "ocrLanguage",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("supportsAllDrives", new Parameter
                {
                    Name = "supportsAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsTeamDrives", new Parameter
                {
                    Name = "supportsTeamDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("useContentAsIndexableText", new Parameter
                {
                    Name = "useContentAsIndexableText",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        /// <summary>Create media upload which supports resumable upload.</summary>
        public class CreateMediaUpload : ResumableUpload<Google.Apis.Drive.v3.Data.File, Google.Apis.Drive.v3.Data.File>
        {
            /// <summary>Data format for the response.</summary>
            public enum AltEnum
            {
                /// <summary>Responses with Content-Type of application/json</summary>
                [StringValue("json")]
                Json
            }

            /// <summary>Data format for the response.</summary>
            /// [default: json]
            [RequestParameter("alt", RequestParameterType.Query)]
            public virtual AltEnum? Alt
            {
                get;
                set;
            }

            /// <summary>Selector specifying which fields to include in a partial response.</summary>
            [RequestParameter("fields", RequestParameterType.Query)]
            public virtual string Fields
            {
                get;
                set;
            }

            /// <summary>API key. Your API key identifies your project and provides you with API access, quota, and
            /// reports. Required unless you provide an OAuth 2.0 token.</summary>
            [RequestParameter("key", RequestParameterType.Query)]
            public virtual string Key
            {
                get;
                set;
            }

            /// <summary>OAuth 2.0 token for the current user.</summary>
            [RequestParameter("oauth_token", RequestParameterType.Query)]
            public virtual string OauthToken
            {
                get;
                set;
            }

            /// <summary>Returns response with indentations and line breaks.</summary>
            /// [default: true]
            [RequestParameter("prettyPrint", RequestParameterType.Query)]
            public virtual bool? PrettyPrint
            {
                get;
                set;
            }

            /// <summary>An opaque string that represents a user for quota purposes. Must not exceed 40
            /// characters.</summary>
            [RequestParameter("quotaUser", RequestParameterType.Query)]
            public virtual string QuotaUser
            {
                get;
                set;
            }

            /// <summary>Deprecated. Please use quotaUser instead.</summary>
            [RequestParameter("userIp", RequestParameterType.Query)]
            public virtual string UserIp
            {
                get;
                set;
            }

            /// <summary>Set to true to opt in to API behavior that aims for all items to have exactly one parent. This
            /// parameter will only take effect if the item is not in a shared drive. Requests that specify more than
            /// one parent will fail.</summary>
            /// [default: false]
            [RequestParameter("enforceSingleParent", RequestParameterType.Query)]
            public virtual bool? EnforceSingleParent
            {
                get;
                set;
            }

            /// <summary>Whether to ignore the domain's default visibility settings for the created file. Domain
            /// administrators can choose to make all uploaded files visible to the domain by default; this parameter
            /// bypasses that behavior for the request. Permissions are still inherited from parent folders.</summary>
            /// [default: false]
            [RequestParameter("ignoreDefaultVisibility", RequestParameterType.Query)]
            public virtual bool? IgnoreDefaultVisibility
            {
                get;
                set;
            }

            /// <summary>Whether to set the 'keepForever' field in the new head revision. This is only applicable to
            /// files with binary content in Google Drive. Only 200 revisions for the file can be kept forever. If the
            /// limit is reached, try deleting pinned revisions.</summary>
            /// [default: false]
            [RequestParameter("keepRevisionForever", RequestParameterType.Query)]
            public virtual bool? KeepRevisionForever
            {
                get;
                set;
            }

            /// <summary>A language hint for OCR processing during image import (ISO 639-1 code).</summary>
            [RequestParameter("ocrLanguage", RequestParameterType.Query)]
            public virtual string OcrLanguage
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Whether to use the uploaded content as indexable text.</summary>
            /// [default: false]
            [RequestParameter("useContentAsIndexableText", RequestParameterType.Query)]
            public virtual bool? UseContentAsIndexableText
            {
                get;
                set;
            }

            /// <summary>Constructs a new Create media upload instance.</summary>
            /// <remarks>
            /// Considerations regarding <paramref name="stream" />:
            /// <list type="bullet">
            /// <item><description>
            /// If <paramref name="stream" /> is seekable, then the stream position will be reset to
            /// <c>0</c> before reading commences. If <paramref name="stream" /> is not
            /// seekable, then it will be read from its current position.
            /// </description></item>
            /// <item><description>
            /// Caller is responsible for maintaining the <paramref name="stream" /> open until the
            /// upload is completed.
            /// </description></item>
            /// <item><description>
            /// Caller is responsible for closing the <paramref name="stream" />.
            /// </description></item>
            /// </list>
            /// </remarks>
            public CreateMediaUpload(IClientService service, Google.Apis.Drive.v3.Data.File body, Stream stream, string contentType)
                : base(service, string.Format("/{0}/{1}{2}", "upload", service.BasePath, "files"), "POST", stream, contentType)
            {
                base.Body = body;
            }
        }

        /// <summary>Permanently deletes a file owned by the user without moving it to the trash. If the file belongs to
        /// a shared drive the user must be an organizer on the parent. If the target is a folder, all descendants owned
        /// by the user are also deleted.</summary>
        public class DeleteRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "delete";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}";

            /// <summary>Constructs a new Delete request.</summary>
            public DeleteRequest(IClientService service, string fileId)
                : base(service)
            {
                FileId = fileId;
                InitParameters();
            }

            /// <summary>Initializes Delete parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("fileId", new Parameter
                {
                    Name = "fileId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("supportsAllDrives", new Parameter
                {
                    Name = "supportsAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsTeamDrives", new Parameter
                {
                    Name = "supportsTeamDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        /// <summary>Permanently deletes all of the user's trashed files.</summary>
        public class EmptyTrashRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>Gets the method name.</summary>
            public override string MethodName => "emptyTrash";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/trash";

            /// <summary>Constructs a new EmptyTrash request.</summary>
            public EmptyTrashRequest(IClientService service)
                : base(service)
            {
                InitParameters();
            }

            /// <summary>Initializes EmptyTrash parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
            }
        }

        /// <summary>Exports a Google Doc to the requested MIME type and returns the exported content. Please note that
        /// the exported content is limited to 10MB.</summary>
        public class ExportRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The MIME type of the format requested for this export.</summary>
            [RequestParameter("mimeType", RequestParameterType.Query)]
            public virtual string MimeType
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "export";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/export";

            /// <summary>Gets the media downloader.</summary>
            public IMediaDownloader MediaDownloader
            {
                get;
                private set;
            }

            /// <summary>Constructs a new Export request.</summary>
            public ExportRequest(IClientService service, string fileId, string mimeType)
                : base(service)
            {
                FileId = fileId;
                MimeType = mimeType;
                MediaDownloader = new MediaDownloader(service);
                InitParameters();
            }

            /// <summary>Initializes Export parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("fileId", new Parameter
                {
                    Name = "fileId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("mimeType", new Parameter
                {
                    Name = "mimeType",
                    IsRequired = true,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
            }

            /// <summary>
            /// <para>Synchronously download the media into the given stream.</para>
            /// <para>Warning: This method hides download errors; use <see cref="M:Google.Apis.Drive.v3.FilesResource.ExportRequest.DownloadWithStatus(System.IO.Stream)" /> instead.</para>
            /// </summary>
            public virtual void Download(Stream stream)
            {
                MediaDownloader.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Synchronously download the media into the given stream.</summary>
            /// <returns>The final status of the download; including whether the download succeeded or failed.</returns>
            public virtual IDownloadProgress DownloadWithStatus(Stream stream)
            {
                return MediaDownloader.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadAsync(Stream stream)
            {
                return MediaDownloader.DownloadAsync(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadAsync(Stream stream, CancellationToken cancellationToken)
            {
                return MediaDownloader.DownloadAsync(GenerateRequestUri(), stream, cancellationToken);
            }

            /// <summary>Synchronously download a range of the media into the given stream.</summary>
            public virtual IDownloadProgress DownloadRange(Stream stream, RangeHeaderValue range)
            {
                return new MediaDownloader(base.Service)
                {
                    Range = range
                }.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download a range of the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadRangeAsync(Stream stream, RangeHeaderValue range, CancellationToken cancellationToken = default(CancellationToken))
            {
                return new MediaDownloader(base.Service)
                {
                    Range = range
                }.DownloadAsync(GenerateRequestUri(), stream, cancellationToken);
            }
        }

        /// <summary>Generates a set of file IDs which can be provided in create or copy requests.</summary>
        public class GenerateIdsRequest : DriveBaseServiceRequest<GeneratedIds>
        {
            /// <summary>The number of IDs to return.</summary>
            /// [default: 10]
            /// [minimum: 1]
            /// [maximum: 1000]
            [RequestParameter("count", RequestParameterType.Query)]
            public virtual int? Count
            {
                get;
                set;
            }

            /// <summary>The space in which the IDs can be used to create new files. Supported values are 'drive' and
            /// 'appDataFolder'.</summary>
            /// [default: drive]
            [RequestParameter("space", RequestParameterType.Query)]
            public virtual string Space
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "generateIds";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/generateIds";

            /// <summary>Constructs a new GenerateIds request.</summary>
            public GenerateIdsRequest(IClientService service)
                : base(service)
            {
                InitParameters();
            }

            /// <summary>Initializes GenerateIds parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("count", new Parameter
                {
                    Name = "count",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "10",
                    Pattern = null
                });
                base.RequestParameters.Add("space", new Parameter
                {
                    Name = "space",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "drive",
                    Pattern = null
                });
            }
        }

        /// <summary>Gets a file's metadata or content by ID.</summary>
        public class GetRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.File>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>Whether the user is acknowledging the risk of downloading known malware or other abusive files.
            /// This is only applicable when alt=media.</summary>
            /// [default: false]
            [RequestParameter("acknowledgeAbuse", RequestParameterType.Query)]
            public virtual bool? AcknowledgeAbuse
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "get";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}";

            /// <summary>Gets the media downloader.</summary>
            public IMediaDownloader MediaDownloader
            {
                get;
                private set;
            }

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service, string fileId)
                : base(service)
            {
                FileId = fileId;
                MediaDownloader = new MediaDownloader(service);
                InitParameters();
            }

            /// <summary>Initializes Get parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("fileId", new Parameter
                {
                    Name = "fileId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("acknowledgeAbuse", new Parameter
                {
                    Name = "acknowledgeAbuse",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsAllDrives", new Parameter
                {
                    Name = "supportsAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsTeamDrives", new Parameter
                {
                    Name = "supportsTeamDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }

            /// <summary>
            /// <para>Synchronously download the media into the given stream.</para>
            /// <para>Warning: This method hides download errors; use <see cref="M:Google.Apis.Drive.v3.FilesResource.GetRequest.DownloadWithStatus(System.IO.Stream)" /> instead.</para>
            /// </summary>
            public virtual void Download(Stream stream)
            {
                MediaDownloader.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Synchronously download the media into the given stream.</summary>
            /// <returns>The final status of the download; including whether the download succeeded or failed.</returns>
            public virtual IDownloadProgress DownloadWithStatus(Stream stream)
            {
                return MediaDownloader.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadAsync(Stream stream)
            {
                return MediaDownloader.DownloadAsync(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadAsync(Stream stream, CancellationToken cancellationToken)
            {
                return MediaDownloader.DownloadAsync(GenerateRequestUri(), stream, cancellationToken);
            }

            /// <summary>Synchronously download a range of the media into the given stream.</summary>
            public virtual IDownloadProgress DownloadRange(Stream stream, RangeHeaderValue range)
            {
                return new MediaDownloader(base.Service)
                {
                    Range = range
                }.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download a range of the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadRangeAsync(Stream stream, RangeHeaderValue range, CancellationToken cancellationToken = default(CancellationToken))
            {
                return new MediaDownloader(base.Service)
                {
                    Range = range
                }.DownloadAsync(GenerateRequestUri(), stream, cancellationToken);
            }
        }

        /// <summary>Lists or searches files.</summary>
        public class ListRequest : DriveBaseServiceRequest<FileList>
        {
            /// <summary>The source of files to list. Deprecated: use 'corpora' instead.</summary>
            public enum CorpusEnum
            {
                /// <summary>Files shared to the user's domain.</summary>
                [StringValue("domain")]
                Domain,
                /// <summary>Files owned by or shared to the user.</summary>
                [StringValue("user")]
                User
            }

            /// <summary>Bodies of items (files/documents) to which the query applies. Supported bodies are 'user',
            /// 'domain', 'drive' and 'allDrives'. Prefer 'user' or 'drive' to 'allDrives' for efficiency.</summary>
            [RequestParameter("corpora", RequestParameterType.Query)]
            public virtual string Corpora
            {
                get;
                set;
            }

            /// <summary>The source of files to list. Deprecated: use 'corpora' instead.</summary>
            [RequestParameter("corpus", RequestParameterType.Query)]
            public virtual CorpusEnum? Corpus
            {
                get;
                set;
            }

            /// <summary>ID of the shared drive to search.</summary>
            [RequestParameter("driveId", RequestParameterType.Query)]
            public virtual string DriveId
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether both My Drive and shared drive items should be included in results. This
            /// parameter will only be effective until June 1, 2020. Afterwards shared drive items will be included in
            /// the results.</summary>
            /// [default: false]
            [RequestParameter("includeItemsFromAllDrives", RequestParameterType.Query)]
            public virtual bool? IncludeItemsFromAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use includeItemsFromAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("includeTeamDriveItems", RequestParameterType.Query)]
            public virtual bool? IncludeTeamDriveItems
            {
                get;
                set;
            }

            /// <summary>A comma-separated list of sort keys. Valid keys are 'createdTime', 'folder',
            /// 'modifiedByMeTime', 'modifiedTime', 'name', 'name_natural', 'quotaBytesUsed', 'recency',
            /// 'sharedWithMeTime', 'starred', and 'viewedByMeTime'. Each key sorts ascending by default, but may be
            /// reversed with the 'desc' modifier. Example usage: ?orderBy=folder,modifiedTime desc,name. Please note
            /// that there is a current limitation for users with approximately one million files in which the requested
            /// sort order is ignored.</summary>
            [RequestParameter("orderBy", RequestParameterType.Query)]
            public virtual string OrderBy
            {
                get;
                set;
            }

            /// <summary>The maximum number of files to return per page. Partial or empty result pages are possible even
            /// before the end of the files list has been reached.</summary>
            /// [default: 100]
            /// [minimum: 1]
            /// [maximum: 1000]
            [RequestParameter("pageSize", RequestParameterType.Query)]
            public virtual int? PageSize
            {
                get;
                set;
            }

            /// <summary>The token for continuing a previous list request on the next page. This should be set to the
            /// value of 'nextPageToken' from the previous response.</summary>
            [RequestParameter("pageToken", RequestParameterType.Query)]
            public virtual string PageToken
            {
                get;
                set;
            }

            /// <summary>A query for filtering the file results. See the "Search for Files" guide for supported
            /// syntax.</summary>
            [RequestParameter("q", RequestParameterType.Query)]
            public virtual string Q
            {
                get;
                set;
            }

            /// <summary>A comma-separated list of spaces to query within the corpus. Supported values are 'drive',
            /// 'appDataFolder' and 'photos'.</summary>
            /// [default: drive]
            [RequestParameter("spaces", RequestParameterType.Query)]
            public virtual string Spaces
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use driveId instead.</summary>
            [RequestParameter("teamDriveId", RequestParameterType.Query)]
            public virtual string TeamDriveId
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "list";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files";

            /// <summary>Constructs a new List request.</summary>
            public ListRequest(IClientService service)
                : base(service)
            {
                InitParameters();
            }

            /// <summary>Initializes List parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("corpora", new Parameter
                {
                    Name = "corpora",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("corpus", new Parameter
                {
                    Name = "corpus",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("driveId", new Parameter
                {
                    Name = "driveId",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("includeItemsFromAllDrives", new Parameter
                {
                    Name = "includeItemsFromAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("includeTeamDriveItems", new Parameter
                {
                    Name = "includeTeamDriveItems",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("orderBy", new Parameter
                {
                    Name = "orderBy",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("pageSize", new Parameter
                {
                    Name = "pageSize",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "100",
                    Pattern = null
                });
                base.RequestParameters.Add("pageToken", new Parameter
                {
                    Name = "pageToken",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("q", new Parameter
                {
                    Name = "q",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("spaces", new Parameter
                {
                    Name = "spaces",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "drive",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsAllDrives", new Parameter
                {
                    Name = "supportsAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsTeamDrives", new Parameter
                {
                    Name = "supportsTeamDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("teamDriveId", new Parameter
                {
                    Name = "teamDriveId",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Updates a file's metadata and/or content with patch semantics.</summary>
        public class UpdateRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.File>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>A comma-separated list of parent IDs to add.</summary>
            [RequestParameter("addParents", RequestParameterType.Query)]
            public virtual string AddParents
            {
                get;
                set;
            }

            /// <summary>Set to true to opt in to API behavior that aims for all items to have exactly one parent. This
            /// parameter will only take effect if the item is not in a shared drive. If the item's owner makes a
            /// request to add a single parent, the item will be removed from all current folders and placed in the
            /// requested folder. Other requests that increase the number of parents will fail, except when the
            /// canAddMyDriveParent file capability is true and a single parent is being added.</summary>
            /// [default: false]
            [RequestParameter("enforceSingleParent", RequestParameterType.Query)]
            public virtual bool? EnforceSingleParent
            {
                get;
                set;
            }

            /// <summary>Whether to set the 'keepForever' field in the new head revision. This is only applicable to
            /// files with binary content in Google Drive. Only 200 revisions for the file can be kept forever. If the
            /// limit is reached, try deleting pinned revisions.</summary>
            /// [default: false]
            [RequestParameter("keepRevisionForever", RequestParameterType.Query)]
            public virtual bool? KeepRevisionForever
            {
                get;
                set;
            }

            /// <summary>A language hint for OCR processing during image import (ISO 639-1 code).</summary>
            [RequestParameter("ocrLanguage", RequestParameterType.Query)]
            public virtual string OcrLanguage
            {
                get;
                set;
            }

            /// <summary>A comma-separated list of parent IDs to remove.</summary>
            [RequestParameter("removeParents", RequestParameterType.Query)]
            public virtual string RemoveParents
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Whether to use the uploaded content as indexable text.</summary>
            /// [default: false]
            [RequestParameter("useContentAsIndexableText", RequestParameterType.Query)]
            public virtual bool? UseContentAsIndexableText
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Google.Apis.Drive.v3.Data.File Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "update";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "PATCH";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}";

            /// <summary>Constructs a new Update request.</summary>
            public UpdateRequest(IClientService service, Google.Apis.Drive.v3.Data.File body, string fileId)
                : base(service)
            {
                FileId = fileId;
                Body = body;
                InitParameters();
            }

            /// <summary>Returns the body of the request.</summary>
            protected override object GetBody()
            {
                return Body;
            }

            /// <summary>Initializes Update parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("fileId", new Parameter
                {
                    Name = "fileId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("addParents", new Parameter
                {
                    Name = "addParents",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("enforceSingleParent", new Parameter
                {
                    Name = "enforceSingleParent",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("keepRevisionForever", new Parameter
                {
                    Name = "keepRevisionForever",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("ocrLanguage", new Parameter
                {
                    Name = "ocrLanguage",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("removeParents", new Parameter
                {
                    Name = "removeParents",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("supportsAllDrives", new Parameter
                {
                    Name = "supportsAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsTeamDrives", new Parameter
                {
                    Name = "supportsTeamDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("useContentAsIndexableText", new Parameter
                {
                    Name = "useContentAsIndexableText",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        /// <summary>Update media upload which supports resumable upload.</summary>
        public class UpdateMediaUpload : ResumableUpload<Google.Apis.Drive.v3.Data.File, Google.Apis.Drive.v3.Data.File>
        {
            /// <summary>Data format for the response.</summary>
            public enum AltEnum
            {
                /// <summary>Responses with Content-Type of application/json</summary>
                [StringValue("json")]
                Json
            }

            /// <summary>Data format for the response.</summary>
            /// [default: json]
            [RequestParameter("alt", RequestParameterType.Query)]
            public virtual AltEnum? Alt
            {
                get;
                set;
            }

            /// <summary>Selector specifying which fields to include in a partial response.</summary>
            [RequestParameter("fields", RequestParameterType.Query)]
            public virtual string Fields
            {
                get;
                set;
            }

            /// <summary>API key. Your API key identifies your project and provides you with API access, quota, and
            /// reports. Required unless you provide an OAuth 2.0 token.</summary>
            [RequestParameter("key", RequestParameterType.Query)]
            public virtual string Key
            {
                get;
                set;
            }

            /// <summary>OAuth 2.0 token for the current user.</summary>
            [RequestParameter("oauth_token", RequestParameterType.Query)]
            public virtual string OauthToken
            {
                get;
                set;
            }

            /// <summary>Returns response with indentations and line breaks.</summary>
            /// [default: true]
            [RequestParameter("prettyPrint", RequestParameterType.Query)]
            public virtual bool? PrettyPrint
            {
                get;
                set;
            }

            /// <summary>An opaque string that represents a user for quota purposes. Must not exceed 40
            /// characters.</summary>
            [RequestParameter("quotaUser", RequestParameterType.Query)]
            public virtual string QuotaUser
            {
                get;
                set;
            }

            /// <summary>Deprecated. Please use quotaUser instead.</summary>
            [RequestParameter("userIp", RequestParameterType.Query)]
            public virtual string UserIp
            {
                get;
                set;
            }

            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>A comma-separated list of parent IDs to add.</summary>
            [RequestParameter("addParents", RequestParameterType.Query)]
            public virtual string AddParents
            {
                get;
                set;
            }

            /// <summary>Set to true to opt in to API behavior that aims for all items to have exactly one parent. This
            /// parameter will only take effect if the item is not in a shared drive. If the item's owner makes a
            /// request to add a single parent, the item will be removed from all current folders and placed in the
            /// requested folder. Other requests that increase the number of parents will fail, except when the
            /// canAddMyDriveParent file capability is true and a single parent is being added.</summary>
            /// [default: false]
            [RequestParameter("enforceSingleParent", RequestParameterType.Query)]
            public virtual bool? EnforceSingleParent
            {
                get;
                set;
            }

            /// <summary>Whether to set the 'keepForever' field in the new head revision. This is only applicable to
            /// files with binary content in Google Drive. Only 200 revisions for the file can be kept forever. If the
            /// limit is reached, try deleting pinned revisions.</summary>
            /// [default: false]
            [RequestParameter("keepRevisionForever", RequestParameterType.Query)]
            public virtual bool? KeepRevisionForever
            {
                get;
                set;
            }

            /// <summary>A language hint for OCR processing during image import (ISO 639-1 code).</summary>
            [RequestParameter("ocrLanguage", RequestParameterType.Query)]
            public virtual string OcrLanguage
            {
                get;
                set;
            }

            /// <summary>A comma-separated list of parent IDs to remove.</summary>
            [RequestParameter("removeParents", RequestParameterType.Query)]
            public virtual string RemoveParents
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Whether to use the uploaded content as indexable text.</summary>
            /// [default: false]
            [RequestParameter("useContentAsIndexableText", RequestParameterType.Query)]
            public virtual bool? UseContentAsIndexableText
            {
                get;
                set;
            }

            /// <summary>Constructs a new Update media upload instance.</summary>
            /// <remarks>
            /// Considerations regarding <paramref name="stream" />:
            /// <list type="bullet">
            /// <item><description>
            /// If <paramref name="stream" /> is seekable, then the stream position will be reset to
            /// <c>0</c> before reading commences. If <paramref name="stream" /> is not
            /// seekable, then it will be read from its current position.
            /// </description></item>
            /// <item><description>
            /// Caller is responsible for maintaining the <paramref name="stream" /> open until the
            /// upload is completed.
            /// </description></item>
            /// <item><description>
            /// Caller is responsible for closing the <paramref name="stream" />.
            /// </description></item>
            /// </list>
            /// </remarks>
            public UpdateMediaUpload(IClientService service, Google.Apis.Drive.v3.Data.File body, string fileId, Stream stream, string contentType)
                : base(service, string.Format("/{0}/{1}{2}", "upload", service.BasePath, "files/{fileId}"), "PATCH", stream, contentType)
            {
                FileId = fileId;
                base.Body = body;
            }
        }

        /// <summary>Subscribes to changes to a file</summary>
        public class WatchRequest : DriveBaseServiceRequest<Channel>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>Whether the user is acknowledging the risk of downloading known malware or other abusive files.
            /// This is only applicable when alt=media.</summary>
            /// [default: false]
            [RequestParameter("acknowledgeAbuse", RequestParameterType.Query)]
            public virtual bool? AcknowledgeAbuse
            {
                get;
                set;
            }

            /// <summary>Deprecated - Whether the requesting application supports both My Drives and shared drives. This
            /// parameter will only be effective until June 1, 2020. Afterwards all applications are assumed to support
            /// shared drives.</summary>
            /// [default: false]
            [RequestParameter("supportsAllDrives", RequestParameterType.Query)]
            public virtual bool? SupportsAllDrives
            {
                get;
                set;
            }

            /// <summary>Deprecated use supportsAllDrives instead.</summary>
            /// [default: false]
            [RequestParameter("supportsTeamDrives", RequestParameterType.Query)]
            public virtual bool? SupportsTeamDrives
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Channel Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "watch";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/watch";

            /// <summary>Gets the media downloader.</summary>
            public IMediaDownloader MediaDownloader
            {
                get;
                private set;
            }

            /// <summary>Constructs a new Watch request.</summary>
            public WatchRequest(IClientService service, Channel body, string fileId)
                : base(service)
            {
                FileId = fileId;
                Body = body;
                MediaDownloader = new MediaDownloader(service);
                InitParameters();
            }

            /// <summary>Returns the body of the request.</summary>
            protected override object GetBody()
            {
                return Body;
            }

            /// <summary>Initializes Watch parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("fileId", new Parameter
                {
                    Name = "fileId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("acknowledgeAbuse", new Parameter
                {
                    Name = "acknowledgeAbuse",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsAllDrives", new Parameter
                {
                    Name = "supportsAllDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("supportsTeamDrives", new Parameter
                {
                    Name = "supportsTeamDrives",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }

            /// <summary>
            /// <para>Synchronously download the media into the given stream.</para>
            /// <para>Warning: This method hides download errors; use <see cref="M:Google.Apis.Drive.v3.FilesResource.WatchRequest.DownloadWithStatus(System.IO.Stream)" /> instead.</para>
            /// </summary>
            public virtual void Download(Stream stream)
            {
                MediaDownloader.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Synchronously download the media into the given stream.</summary>
            /// <returns>The final status of the download; including whether the download succeeded or failed.</returns>
            public virtual IDownloadProgress DownloadWithStatus(Stream stream)
            {
                return MediaDownloader.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadAsync(Stream stream)
            {
                return MediaDownloader.DownloadAsync(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadAsync(Stream stream, CancellationToken cancellationToken)
            {
                return MediaDownloader.DownloadAsync(GenerateRequestUri(), stream, cancellationToken);
            }

            /// <summary>Synchronously download a range of the media into the given stream.</summary>
            public virtual IDownloadProgress DownloadRange(Stream stream, RangeHeaderValue range)
            {
                return new MediaDownloader(base.Service)
                {
                    Range = range
                }.Download(GenerateRequestUri(), stream);
            }

            /// <summary>Asynchronously download a range of the media into the given stream.</summary>
            public virtual Task<IDownloadProgress> DownloadRangeAsync(Stream stream, RangeHeaderValue range, CancellationToken cancellationToken = default(CancellationToken))
            {
                return new MediaDownloader(base.Service)
                {
                    Range = range
                }.DownloadAsync(GenerateRequestUri(), stream, cancellationToken);
            }
        }

        private const string Resource = "files";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public FilesResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Creates a copy of a file and applies any requested updates with patch semantics.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        public virtual CopyRequest Copy(Google.Apis.Drive.v3.Data.File body, string fileId)
        {
            return new CopyRequest(service, body, fileId);
        }

        /// <summary>Creates a new file.</summary>
        /// <param name="body">The body of the request.</param>
        public virtual CreateRequest Create(Google.Apis.Drive.v3.Data.File body)
        {
            return new CreateRequest(service, body);
        }

        /// <summary>Creates a new file.</summary>
        /// <remarks>
        /// Considerations regarding <paramref name="stream" />:
        /// <list type="bullet">
        /// <item><description>
        /// If <paramref name="stream" /> is seekable, then the stream position will be reset to
        /// <c>0</c> before reading commences. If <paramref name="stream" /> is not
        /// seekable, then it will be read from its current position.
        /// </description></item>
        /// <item><description>
        /// Caller is responsible for maintaining the <paramref name="stream" /> open until the
        /// upload is completed.
        /// </description></item>
        /// <item><description>
        /// Caller is responsible for closing the <paramref name="stream" />.
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <param name="body">The body of the request.</param>
        /// <param name="stream">The stream to upload. See remarks for further information.</param>
        /// <param name="contentType">The content type of the stream to upload.</param>
        public virtual CreateMediaUpload Create(Google.Apis.Drive.v3.Data.File body, Stream stream, string contentType)
        {
            return new CreateMediaUpload(service, body, stream, contentType);
        }

        /// <summary>Permanently deletes a file owned by the user without moving it to the trash. If the file belongs to
        /// a shared drive the user must be an organizer on the parent. If the target is a folder, all descendants owned
        /// by the user are also deleted.</summary>
        /// <param name="fileId">The ID of the file.</param>
        public virtual DeleteRequest Delete(string fileId)
        {
            return new DeleteRequest(service, fileId);
        }

        /// <summary>Permanently deletes all of the user's trashed files.</summary>
        public virtual EmptyTrashRequest EmptyTrash()
        {
            return new EmptyTrashRequest(service);
        }

        /// <summary>Exports a Google Doc to the requested MIME type and returns the exported content. Please note that
        /// the exported content is limited to 10MB.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="mimeType">The MIME type of the format
        /// requested for this export.</param>
        public virtual ExportRequest Export(string fileId, string mimeType)
        {
            return new ExportRequest(service, fileId, mimeType);
        }

        /// <summary>Generates a set of file IDs which can be provided in create or copy requests.</summary>
        public virtual GenerateIdsRequest GenerateIds()
        {
            return new GenerateIdsRequest(service);
        }

        /// <summary>Gets a file's metadata or content by ID.</summary>
        /// <param name="fileId">The ID of the file.</param>
        public virtual GetRequest Get(string fileId)
        {
            return new GetRequest(service, fileId);
        }

        /// <summary>Lists or searches files.</summary>
        public virtual ListRequest List()
        {
            return new ListRequest(service);
        }

        /// <summary>Updates a file's metadata and/or content with patch semantics.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        public virtual UpdateRequest Update(Google.Apis.Drive.v3.Data.File body, string fileId)
        {
            return new UpdateRequest(service, body, fileId);
        }

        /// <summary>Updates a file's metadata and/or content with patch semantics.</summary>
        /// <remarks>
        /// Considerations regarding <paramref name="stream" />:
        /// <list type="bullet">
        /// <item><description>
        /// If <paramref name="stream" /> is seekable, then the stream position will be reset to
        /// <c>0</c> before reading commences. If <paramref name="stream" /> is not
        /// seekable, then it will be read from its current position.
        /// </description></item>
        /// <item><description>
        /// Caller is responsible for maintaining the <paramref name="stream" /> open until the
        /// upload is completed.
        /// </description></item>
        /// <item><description>
        /// Caller is responsible for closing the <paramref name="stream" />.
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="stream">The stream to upload. See remarks for further information.</param>
        /// <param name="contentType">The content type of the stream to upload.</param>
        public virtual UpdateMediaUpload Update(Google.Apis.Drive.v3.Data.File body, string fileId, Stream stream, string contentType)
        {
            return new UpdateMediaUpload(service, body, fileId, stream, contentType);
        }

        /// <summary>Subscribes to changes to a file</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        public virtual WatchRequest Watch(Channel body, string fileId)
        {
            return new WatchRequest(service, body, fileId);
        }
    }
}
