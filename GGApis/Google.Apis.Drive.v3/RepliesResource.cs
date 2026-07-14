using Google.Apis.Discovery;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "replies" collection of methods.</summary>
    public class RepliesResource
    {
        /// <summary>Creates a new reply to a comment.</summary>
        public class CreateRequest : DriveBaseServiceRequest<Reply>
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
            private Reply Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "create";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments/{commentId}/replies";

            /// <summary>Constructs a new Create request.</summary>
            public CreateRequest(IClientService service, Reply body, string fileId, string commentId)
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

        /// <summary>Deletes a reply.</summary>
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

            /// <summary>The ID of the reply.</summary>
            [RequestParameter("replyId", RequestParameterType.Path)]
            public virtual string ReplyId
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "delete";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments/{commentId}/replies/{replyId}";

            /// <summary>Constructs a new Delete request.</summary>
            public DeleteRequest(IClientService service, string fileId, string commentId, string replyId)
                : base(service)
            {
                FileId = fileId;
                CommentId = commentId;
                ReplyId = replyId;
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
                base.RequestParameters.Add("replyId", new Parameter
                {
                    Name = "replyId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Gets a reply by ID.</summary>
        public class GetRequest : DriveBaseServiceRequest<Reply>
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

            /// <summary>The ID of the reply.</summary>
            [RequestParameter("replyId", RequestParameterType.Path)]
            public virtual string ReplyId
            {
                get;
                private set;
            }

            /// <summary>Whether to return deleted replies. Deleted replies will not include their original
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
            public override string RestPath => "files/{fileId}/comments/{commentId}/replies/{replyId}";

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service, string fileId, string commentId, string replyId)
                : base(service)
            {
                FileId = fileId;
                CommentId = commentId;
                ReplyId = replyId;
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
                base.RequestParameters.Add("replyId", new Parameter
                {
                    Name = "replyId",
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

        /// <summary>Lists a comment's replies.</summary>
        public class ListRequest : DriveBaseServiceRequest<ReplyList>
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

            /// <summary>Whether to include deleted replies. Deleted replies will not include their original
            /// content.</summary>
            /// [default: false]
            [RequestParameter("includeDeleted", RequestParameterType.Query)]
            public virtual bool? IncludeDeleted
            {
                get;
                set;
            }

            /// <summary>The maximum number of replies to return per page.</summary>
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

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "list";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments/{commentId}/replies";

            /// <summary>Constructs a new List request.</summary>
            public ListRequest(IClientService service, string fileId, string commentId)
                : base(service)
            {
                FileId = fileId;
                CommentId = commentId;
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
            }
        }

        /// <summary>Updates a reply with patch semantics.</summary>
        public class UpdateRequest : DriveBaseServiceRequest<Reply>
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

            /// <summary>The ID of the reply.</summary>
            [RequestParameter("replyId", RequestParameterType.Path)]
            public virtual string ReplyId
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Reply Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "update";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "PATCH";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/comments/{commentId}/replies/{replyId}";

            /// <summary>Constructs a new Update request.</summary>
            public UpdateRequest(IClientService service, Reply body, string fileId, string commentId, string replyId)
                : base(service)
            {
                FileId = fileId;
                CommentId = commentId;
                ReplyId = replyId;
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
                base.RequestParameters.Add("replyId", new Parameter
                {
                    Name = "replyId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        private const string Resource = "replies";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public RepliesResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Creates a new reply to a comment.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the comment.</param>
        public virtual CreateRequest Create(Reply body, string fileId, string commentId)
        {
            return new CreateRequest(service, body, fileId, commentId);
        }

        /// <summary>Deletes a reply.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the
        /// comment.</param>
        /// <param name="replyId">The ID of the reply.</param>
        public virtual DeleteRequest Delete(string fileId, string commentId, string replyId)
        {
            return new DeleteRequest(service, fileId, commentId, replyId);
        }

        /// <summary>Gets a reply by ID.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the
        /// comment.</param>
        /// <param name="replyId">The ID of the reply.</param>
        public virtual GetRequest Get(string fileId, string commentId, string replyId)
        {
            return new GetRequest(service, fileId, commentId, replyId);
        }

        /// <summary>Lists a comment's replies.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the comment.</param>
        public virtual ListRequest List(string fileId, string commentId)
        {
            return new ListRequest(service, fileId, commentId);
        }

        /// <summary>Updates a reply with patch semantics.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="commentId">The ID of the
        /// comment.</param>
        /// <param name="replyId">The ID of the reply.</param>
        public virtual UpdateRequest Update(Reply body, string fileId, string commentId, string replyId)
        {
            return new UpdateRequest(service, body, fileId, commentId, replyId);
        }
    }
}
