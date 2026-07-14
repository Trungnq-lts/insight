using Google.Apis.Discovery;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "comments" collection of methods.</summary>
    public class CommentsResource
    {
        /// <summary>Creates a new comment on a file.</summary>
        public class CreateRequest : DriveBaseServiceRequest<Comment>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Comment Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "create";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments";

            /// <summary>Constructs a new Create request.</summary>
            public CreateRequest(IClientService service, Comment body, string fileId)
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

            /// <summary>Initializes Create parameter list.</summary>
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
            }
        }

        /// <summary>Deletes a comment.</summary>
        public class DeleteRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the comment.</summary>
            [RequestParameter("commentId", RequestParameterType.Path)]
            public virtual string CommentId
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "delete";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments/{commentId}";

            /// <summary>Constructs a new Delete request.</summary>
            public DeleteRequest(IClientService service, string fileId, string commentId)
                : base(service)
            {
                FileId = fileId;
                CommentId = commentId;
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
                base.RequestParameters.Add("commentId", new Parameter
                {
                    Name = "commentId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Gets a comment by ID.</summary>
        public class GetRequest : DriveBaseServiceRequest<Comment>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the comment.</summary>
            [RequestParameter("commentId", RequestParameterType.Path)]
            public virtual string CommentId
            {
                get;
                private set;
            }

            /// <summary>Whether to return deleted comments. Deleted comments will not include their original
            /// content.</summary>
            /// [default: false]
            [RequestParameter("includeDeleted", RequestParameterType.Query)]
            public virtual bool? IncludeDeleted
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "get";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments/{commentId}";

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service, string fileId, string commentId)
                : base(service)
            {
                FileId = fileId;
                CommentId = commentId;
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
                base.RequestParameters.Add("commentId", new Parameter
                {
                    Name = "commentId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("includeDeleted", new Parameter
                {
                    Name = "includeDeleted",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        /// <summary>Lists a file's comments.</summary>
        public class ListRequest : DriveBaseServiceRequest<CommentList>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>Whether to include deleted comments. Deleted comments will not include their original
            /// content.</summary>
            /// [default: false]
            [RequestParameter("includeDeleted", RequestParameterType.Query)]
            public virtual bool? IncludeDeleted
            {
                get;
                set;
            }

            /// <summary>The maximum number of comments to return per page.</summary>
            /// [default: 20]
            /// [minimum: 1]
            /// [maximum: 100]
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

            /// <summary>The minimum value of 'modifiedTime' for the result comments (RFC 3339 date-time).</summary>
            [RequestParameter("startModifiedTime", RequestParameterType.Query)]
            public virtual string StartModifiedTime
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "list";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments";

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
                base.RequestParameters.Add("includeDeleted", new Parameter
                {
                    Name = "includeDeleted",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("pageSize", new Parameter
                {
                    Name = "pageSize",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "20",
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
                base.RequestParameters.Add("startModifiedTime", new Parameter
                {
                    Name = "startModifiedTime",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Updates a comment with patch semantics.</summary>
        public class UpdateRequest : DriveBaseServiceRequest<Comment>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the comment.</summary>
            [RequestParameter("commentId", RequestParameterType.Path)]
            public virtual string CommentId
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Comment Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "update";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "PATCH";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments/{commentId}";

            /// <summary>Constructs a new Update request.</summary>
            public UpdateRequest(IClientService service, Comment body, string fileId, string commentId)
                : base(service)
            {
                FileId = fileId;
                CommentId = commentId;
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
                base.RequestParameters.Add("commentId", new Parameter
                {
                    Name = "commentId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        private const string Resource = "comments";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public CommentsResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Creates a new comment on a file.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        public virtual CreateRequest Create(Comment body, string fileId)
        {
            return new CreateRequest(service, body, fileId);
        }

        /// <summary>Deletes a comment.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the comment.</param>
        public virtual DeleteRequest Delete(string fileId, string commentId)
        {
            return new DeleteRequest(service, fileId, commentId);
        }

        /// <summary>Gets a comment by ID.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the comment.</param>
        public virtual GetRequest Get(string fileId, string commentId)
        {
            return new GetRequest(service, fileId, commentId);
        }

        /// <summary>Lists a file's comments.</summary>
        /// <param name="fileId">The ID of the file.</param>
        public virtual ListRequest List(string fileId)
        {
            return new ListRequest(service, fileId);
        }

        /// <summary>Updates a comment with patch semantics.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the comment.</param>
        public virtual UpdateRequest Update(Comment body, string fileId, string commentId)
        {
            return new UpdateRequest(service, body, fileId, commentId);
        }
    }
}
