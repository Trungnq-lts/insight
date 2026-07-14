using Google.Apis.Discovery;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "teamdrives" collection of methods.</summary>
    public class TeamdrivesResource
    {
        /// <summary>Deprecated use drives.create instead.</summary>
        public class CreateRequest : DriveBaseServiceRequest<TeamDrive>
        {
            /// <summary>An ID, such as a random UUID, which uniquely identifies this user's request for idempotent
            /// creation of a Team Drive. A repeated request by the same user and with the same request ID will avoid
            /// creating duplicates by attempting to create the same Team Drive. If the Team Drive already exists a 409
            /// error will be returned.</summary>
            [RequestParameter("requestId", RequestParameterType.Query)]
            public virtual string RequestId
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private TeamDrive Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "create";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "teamdrives";

            /// <summary>Constructs a new Create request.</summary>
            public CreateRequest(IClientService service, TeamDrive body, string requestId)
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

        /// <summary>Deprecated use drives.delete instead.</summary>
        public class DeleteRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>The ID of the Team Drive</summary>
            [RequestParameter("teamDriveId", RequestParameterType.Path)]
            public virtual string TeamDriveId
            {
                get;
                private set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "delete";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "teamdrives/{teamDriveId}";

            /// <summary>Constructs a new Delete request.</summary>
            public DeleteRequest(IClientService service, string teamDriveId)
                : base(service)
            {
                TeamDriveId = teamDriveId;
                InitParameters();
            }

            /// <summary>Initializes Delete parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("teamDriveId", new Parameter
                {
                    Name = "teamDriveId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
            }
        }

        /// <summary>Deprecated use drives.get instead.</summary>
        public class GetRequest : DriveBaseServiceRequest<TeamDrive>
        {
            /// <summary>The ID of the Team Drive</summary>
            [RequestParameter("teamDriveId", RequestParameterType.Path)]
            public virtual string TeamDriveId
            {
                get;
                private set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if they are an administrator of the domain to which the Team Drive belongs.</summary>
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
            public override string RestPath => "teamdrives/{teamDriveId}";

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service, string teamDriveId)
                : base(service)
            {
                TeamDriveId = teamDriveId;
                InitParameters();
            }

            /// <summary>Initializes Get parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("teamDriveId", new Parameter
                {
                    Name = "teamDriveId",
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

        /// <summary>Deprecated use drives.list instead.</summary>
        public class ListRequest : DriveBaseServiceRequest<TeamDriveList>
        {
            /// <summary>Maximum number of Team Drives to return.</summary>
            /// [default: 10]
            /// [minimum: 1]
            /// [maximum: 100]
            [RequestParameter("pageSize", RequestParameterType.Query)]
            public virtual int? PageSize
            {
                get;
                set;
            }

            /// <summary>Page token for Team Drives.</summary>
            [RequestParameter("pageToken", RequestParameterType.Query)]
            public virtual string PageToken
            {
                get;
                set;
            }

            /// <summary>Query string for searching Team Drives.</summary>
            [RequestParameter("q", RequestParameterType.Query)]
            public virtual string Q
            {
                get;
                set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then all Team Drives of the domain
            /// in which the requester is an administrator are returned.</summary>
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
            public override string RestPath => "teamdrives";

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

        /// <summary>Deprecated use drives.update instead</summary>
        public class UpdateRequest : DriveBaseServiceRequest<TeamDrive>
        {
            /// <summary>The ID of the Team Drive</summary>
            [RequestParameter("teamDriveId", RequestParameterType.Path)]
            public virtual string TeamDriveId
            {
                get;
                private set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if they are an administrator of the domain to which the Team Drive belongs.</summary>
            /// [default: false]
            [RequestParameter("useDomainAdminAccess", RequestParameterType.Query)]
            public virtual bool? UseDomainAdminAccess
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private TeamDrive Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "update";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "PATCH";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "teamdrives/{teamDriveId}";

            /// <summary>Constructs a new Update request.</summary>
            public UpdateRequest(IClientService service, TeamDrive body, string teamDriveId)
                : base(service)
            {
                TeamDriveId = teamDriveId;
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
                base.RequestParameters.Add("teamDriveId", new Parameter
                {
                    Name = "teamDriveId",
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

        private const string Resource = "teamdrives";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public TeamdrivesResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Deprecated use drives.create instead.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="requestId">An ID, such as a random UUID, which uniquely identifies this user's request for idempotent
        /// creation of a Team Drive. A repeated request by the same user and with the same request ID will avoid creating
        /// duplicates by attempting to create the same Team Drive. If the Team Drive already exists a 409 error will be
        /// returned.</param>
        public virtual CreateRequest Create(TeamDrive body, string requestId)
        {
            return new CreateRequest(service, body, requestId);
        }

        /// <summary>Deprecated use drives.delete instead.</summary>
        /// <param name="teamDriveId">The ID of the Team Drive</param>
        public virtual DeleteRequest Delete(string teamDriveId)
        {
            return new DeleteRequest(service, teamDriveId);
        }

        /// <summary>Deprecated use drives.get instead.</summary>
        /// <param name="teamDriveId">The ID of the Team Drive</param>
        public virtual GetRequest Get(string teamDriveId)
        {
            return new GetRequest(service, teamDriveId);
        }

        /// <summary>Deprecated use drives.list instead.</summary>
        public virtual ListRequest List()
        {
            return new ListRequest(service);
        }

        /// <summary>Deprecated use drives.update instead</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="teamDriveId">The ID of the Team Drive</param>
        public virtual UpdateRequest Update(TeamDrive body, string teamDriveId)
        {
            return new UpdateRequest(service, body, teamDriveId);
        }
    }
}
