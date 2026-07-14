using Google.Apis.Discovery;
using Google.Apis.Download;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util;
using System.IO;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "revisions" collection of methods.</summary>
    public class RevisionsResource
    {
        /// <summary>Permanently deletes a file version. You can only delete revisions for files with binary content in
        /// Google Drive, like images or videos. Revisions for other files, like Google Docs or Sheets, and the last
        /// remaining file version can't be deleted.</summary>
        public class DeleteRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the revision.</summary>
            [RequestParameter("revisionId", RequestParameterType.Path)]
            public virtual string RevisionId
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "delete";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/revisions/{revisionId}";

            /// <summary>Constructs a new Delete request.</summary>
            public DeleteRequest(IClientService service, string fileId, string revisionId)
                : base(service)
            {
                FileId = fileId;
                RevisionId = revisionId;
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
                base.RequestParameters.Add("revisionId", new Parameter
                {
                    Name = "revisionId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Gets a revision's metadata or content by ID.</summary>
        public class GetRequest : DriveBaseServiceRequest<Revision>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the revision.</summary>
            [RequestParameter("revisionId", RequestParameterType.Path)]
            public virtual string RevisionId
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

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "get";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/revisions/{revisionId}";

            /// <summary>Gets the media downloader.</summary>
            public IMediaDownloader MediaDownloader
            {
                get;
                private set;
            }

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service, string fileId, string revisionId)
                : base(service)
            {
                FileId = fileId;
                RevisionId = revisionId;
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
                base.RequestParameters.Add("revisionId", new Parameter
                {
                    Name = "revisionId",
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
            }

            /// <summary>
            /// <para>Synchronously download the media into the given stream.</para>
            /// <para>Warning: This method hides download errors; use <see cref="M:Google.Apis.Drive.v3.RevisionsResource.GetRequest.DownloadWithStatus(System.IO.Stream)" /> instead.</para>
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

        /// <summary>Lists a file's revisions.</summary>
        public class ListRequest : DriveBaseServiceRequest<RevisionList>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The maximum number of revisions to return per page.</summary>
            /// [default: 200]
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

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "list";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/revisions";

            /// <summary>Constructs a new List request.</summary>
            public ListRequest(IClientService service, string fileId)
                : base(service)
            {
                FileId = fileId;
                InitParameters();
            }

            /// <summary>Initializes List parameter list.</summary>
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
                base.RequestParameters.Add("pageSize", new Parameter
                {
                    Name = "pageSize",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "200",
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
            }
        }

        /// <summary>Updates a revision with patch semantics.</summary>
        public class UpdateRequest : DriveBaseServiceRequest<Revision>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the revision.</summary>
            [RequestParameter("revisionId", RequestParameterType.Path)]
            public virtual string RevisionId
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Revision Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "update";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "PATCH";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/revisions/{revisionId}";

            /// <summary>Constructs a new Update request.</summary>
            public UpdateRequest(IClientService service, Revision body, string fileId, string revisionId)
                : base(service)
            {
                FileId = fileId;
                RevisionId = revisionId;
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
                base.RequestParameters.Add("revisionId", new Parameter
                {
                    Name = "revisionId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        private const string Resource = "revisions";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public RevisionsResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Permanently deletes a file version. You can only delete revisions for files with binary content in
        /// Google Drive, like images or videos. Revisions for other files, like Google Docs or Sheets, and the last
        /// remaining file version can't be deleted.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="revisionId">The ID of the
        /// revision.</param>
        public virtual DeleteRequest Delete(string fileId, string revisionId)
        {
            return new DeleteRequest(service, fileId, revisionId);
        }

        /// <summary>Gets a revision's metadata or content by ID.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="revisionId">The ID of the
        /// revision.</param>
        public virtual GetRequest Get(string fileId, string revisionId)
        {
            return new GetRequest(service, fileId, revisionId);
        }

        /// <summary>Lists a file's revisions.</summary>
        /// <param name="fileId">The ID of the file.</param>
        public virtual ListRequest List(string fileId)
        {
            return new ListRequest(service, fileId);
        }

        /// <summary>Updates a revision with patch semantics.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="revisionId">The ID of the
        /// revision.</param>
        public virtual UpdateRequest Update(Revision body, string fileId, string revisionId)
        {
            return new UpdateRequest(service, body, fileId, revisionId);
        }
    }
}
