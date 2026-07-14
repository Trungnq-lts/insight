using Google.Apis.Discovery;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "drives" collection of methods.</summary>
    public class DrivesResource
    {
        /// <summary>Creates a new shared drive.</summary>
        public class CreateRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.Drive>
        {
            /// <summary>An ID, such as a random UUID, which uniquely identifies this user's request for idempotent
            /// creation of a shared drive. A repeated request by the same user and with the same request ID will avoid
            /// creating duplicates by attempting to create the same shared drive. If the shared drive already exists a
            /// 409 error will be returned.</summary>
            [RequestParameter("requestId", RequestParameterType.Query)]
            public virtual string RequestId
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Google.Apis.Drive.v3.Data.Drive Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "create";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "drives";

            /// <summary>Constructs a new Create request.</summary>
            public CreateRequest(IClientService service, Google.Apis.Drive.v3.Data.Drive body, string requestId)
                : base(service)
            {
                RequestId = requestId;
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
                base.RequestParameters.Add("requestId", new Parameter
                {
                    Name = "requestId",
                    IsRequired = true,
                    ParameterType = "query",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Permanently deletes a shared drive for which the user is an organizer. The shared drive cannot
        /// contain any untrashed items.</summary>
        public class DeleteRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>The ID of the shared drive.</summary>
            [RequestParameter("driveId", RequestParameterType.Path)]
            public virtual string DriveId
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "delete";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "drives/{driveId}";

            /// <summary>Constructs a new Delete request.</summary>
            public DeleteRequest(IClientService service, string driveId)
                : base(service)
            {
                DriveId = driveId;
                InitParameters();
            }

            /// <summary>Initializes Delete parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("driveId", new Parameter
                {
                    Name = "driveId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Gets a shared drive's metadata by ID.</summary>
        public class GetRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.Drive>
        {
            /// <summary>The ID of the shared drive.</summary>
            [RequestParameter("driveId", RequestParameterType.Path)]
            public virtual string DriveId
            {
                get;
                private set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if they are an administrator of the domain to which the shared drive belongs.</summary>
            /// [default: false]
            [RequestParameter("useDomainAdminAccess", RequestParameterType.Query)]
            public virtual bool? UseDomainAdminAccess
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "get";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "drives/{driveId}";

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service, string driveId)
                : base(service)
            {
                DriveId = driveId;
                InitParameters();
            }

            /// <summary>Initializes Get parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("driveId", new Parameter
                {
                    Name = "driveId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("useDomainAdminAccess", new Parameter
                {
                    Name = "useDomainAdminAccess",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        /// <summary>Hides a shared drive from the default view.</summary>
        public class HideRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.Drive>
        {
            /// <summary>The ID of the shared drive.</summary>
            [RequestParameter("driveId", RequestParameterType.Path)]
            public virtual string DriveId
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "hide";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "drives/{driveId}/hide";

            /// <summary>Constructs a new Hide request.</summary>
            public HideRequest(IClientService service, string driveId)
                : base(service)
            {
                DriveId = driveId;
                InitParameters();
            }

            /// <summary>Initializes Hide parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("driveId", new Parameter
                {
                    Name = "driveId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Lists the user's shared drives.</summary>
        public class ListRequest : DriveBaseServiceRequest<DriveList>
        {
            /// <summary>Maximum number of shared drives to return.</summary>
            /// [default: 10]
            /// [minimum: 1]
            /// [maximum: 100]
            [RequestParameter("pageSize", RequestParameterType.Query)]
            public virtual int? PageSize
            {
                get;
                set;
            }

            /// <summary>Page token for shared drives.</summary>
            [RequestParameter("pageToken", RequestParameterType.Query)]
            public virtual string PageToken
            {
                get;
                set;
            }

            /// <summary>Query string for searching shared drives.</summary>
            [RequestParameter("q", RequestParameterType.Query)]
            public virtual string Q
            {
                get;
                set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then all shared drives of the
            /// domain in which the requester is an administrator are returned.</summary>
            /// [default: false]
            [RequestParameter("useDomainAdminAccess", RequestParameterType.Query)]
            public virtual bool? UseDomainAdminAccess
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "list";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "drives";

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
                base.RequestParameters.Add("pageSize", new Parameter
                {
                    Name = "pageSize",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "10",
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
                base.RequestParameters.Add("useDomainAdminAccess", new Parameter
                {
                    Name = "useDomainAdminAccess",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        /// <summary>Restores a shared drive to the default view.</summary>
        public class UnhideRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.Drive>
        {
            /// <summary>The ID of the shared drive.</summary>
            [RequestParameter("driveId", RequestParameterType.Path)]
            public virtual string DriveId
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "unhide";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "drives/{driveId}/unhide";

            /// <summary>Constructs a new Unhide request.</summary>
            public UnhideRequest(IClientService service, string driveId)
                : base(service)
            {
                DriveId = driveId;
                InitParameters();
            }

            /// <summary>Initializes Unhide parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("driveId", new Parameter
                {
                    Name = "driveId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Updates the metadate for a shared drive.</summary>
        public class UpdateRequest : DriveBaseServiceRequest<Google.Apis.Drive.v3.Data.Drive>
        {
            /// <summary>The ID of the shared drive.</summary>
            [RequestParameter("driveId", RequestParameterType.Path)]
            public virtual string DriveId
            {
                get;
                private set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if they are an administrator of the domain to which the shared drive belongs.</summary>
            /// [default: false]
            [RequestParameter("useDomainAdminAccess", RequestParameterType.Query)]
            public virtual bool? UseDomainAdminAccess
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Google.Apis.Drive.v3.Data.Drive Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "update";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "PATCH";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "drives/{driveId}";

            /// <summary>Constructs a new Update request.</summary>
            public UpdateRequest(IClientService service, Google.Apis.Drive.v3.Data.Drive body, string driveId)
                : base(service)
            {
                DriveId = driveId;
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
                base.RequestParameters.Add("driveId", new Parameter
                {
                    Name = "driveId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("useDomainAdminAccess", new Parameter
                {
                    Name = "useDomainAdminAccess",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
            }
        }

        private const string Resource = "drives";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public DrivesResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Creates a new shared drive.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="requestId">An ID, such as a random UUID, which uniquely identifies this user's request for idempotent
        /// creation of a shared drive. A repeated request by the same user and with the same request ID will avoid creating
        /// duplicates by attempting to create the same shared drive. If the shared drive already exists a 409 error will be
        /// returned.</param>
        public virtual CreateRequest Create(Google.Apis.Drive.v3.Data.Drive body, string requestId)
        {
            return new CreateRequest(service, body, requestId);
        }

        /// <summary>Permanently deletes a shared drive for which the user is an organizer. The shared drive cannot
        /// contain any untrashed items.</summary>
        /// <param name="driveId">The ID of the shared drive.</param>
        public virtual DeleteRequest Delete(string driveId)
        {
            return new DeleteRequest(service, driveId);
        }

        /// <summary>Gets a shared drive's metadata by ID.</summary>
        /// <param name="driveId">The ID of the shared drive.</param>
        public virtual GetRequest Get(string driveId)
        {
            return new GetRequest(service, driveId);
        }

        /// <summary>Hides a shared drive from the default view.</summary>
        /// <param name="driveId">The ID of the shared drive.</param>
        public virtual HideRequest Hide(string driveId)
        {
            return new HideRequest(service, driveId);
        }

        /// <summary>Lists the user's shared drives.</summary>
        public virtual ListRequest List()
        {
            return new ListRequest(service);
        }

        /// <summary>Restores a shared drive to the default view.</summary>
        /// <param name="driveId">The ID of the shared drive.</param>
        public virtual UnhideRequest Unhide(string driveId)
        {
            return new UnhideRequest(service, driveId);
        }

        /// <summary>Updates the metadate for a shared drive.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="driveId">The ID of the shared drive.</param>
        public virtual UpdateRequest Update(Google.Apis.Drive.v3.Data.Drive body, string driveId)
        {
            return new UpdateRequest(service, body, driveId);
        }
    }
}
