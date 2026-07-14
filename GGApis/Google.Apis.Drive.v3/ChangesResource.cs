using Google.Apis.Discovery;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "changes" collection of methods.</summary>
    public class ChangesResource
    {
        /// <summary>Gets the starting pageToken for listing future changes.</summary>
        public class GetStartPageTokenRequest : DriveBaseServiceRequest<StartPageToken>
        {
            /// <summary>The ID of the shared drive for which the starting pageToken for listing future changes from
            /// that shared drive will be returned.</summary>
            [RequestParameter("driveId", RequestParameterType.Query)]
            public virtual string DriveId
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
            public override string MethodName => "getStartPageToken";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "changes/startPageToken";

            /// <summary>Constructs a new GetStartPageToken request.</summary>
            public GetStartPageTokenRequest(IClientService service)
                : base(service)
            {
                InitParameters();
            }

            /// <summary>Initializes GetStartPageToken parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("driveId", new Parameter
                {
                    Name = "driveId",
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

        /// <summary>Lists the changes for a user or shared drive.</summary>
        public class ListRequest : DriveBaseServiceRequest<ChangeList>
        {
            /// <summary>The token for continuing a previous list request on the next page. This should be set to the
            /// value of 'nextPageToken' from the previous response or to the response from the getStartPageToken
            /// method.</summary>
            [RequestParameter("pageToken", RequestParameterType.Query)]
            public virtual string PageToken
            {
                get;
                private set;
            }

            /// <summary>The shared drive from which changes will be returned. If specified the change IDs will be
            /// reflective of the shared drive; use the combined drive ID and change ID as an identifier.</summary>
            [RequestParameter("driveId", RequestParameterType.Query)]
            public virtual string DriveId
            {
                get;
                set;
            }

            /// <summary>Whether changes should include the file resource if the file is still accessible by the user at
            /// the time of the request, even when a file was removed from the list of changes and there will be no
            /// further change entries for this file.</summary>
            /// [default: false]
            [RequestParameter("includeCorpusRemovals", RequestParameterType.Query)]
            public virtual bool? IncludeCorpusRemovals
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

            /// <summary>Whether to include changes indicating that items have been removed from the list of changes,
            /// for example by deletion or loss of access.</summary>
            /// [default: true]
            [RequestParameter("includeRemoved", RequestParameterType.Query)]
            public virtual bool? IncludeRemoved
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

            /// <summary>The maximum number of changes to return per page.</summary>
            /// [default: 100]
            /// [minimum: 1]
            /// [maximum: 1000]
            [RequestParameter("pageSize", RequestParameterType.Query)]
            public virtual int? PageSize
            {
                get;
                set;
            }

            /// <summary>Whether to restrict the results to changes inside the My Drive hierarchy. This omits changes to
            /// files such as those in the Application Data folder or shared files which have not been added to My
            /// Drive.</summary>
            /// [default: false]
            [RequestParameter("restrictToMyDrive", RequestParameterType.Query)]
            public virtual bool? RestrictToMyDrive
            {
                get;
                set;
            }

            /// <summary>A comma-separated list of spaces to query within the user corpus. Supported values are 'drive',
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
            public override string RestPath => "changes";

            /// <summary>Constructs a new List request.</summary>
            public ListRequest(IClientService service, string pageToken)
                : base(service)
            {
                PageToken = pageToken;
                InitParameters();
            }

            /// <summary>Initializes List parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
                base.RequestParameters.Add("pageToken", new Parameter
                {
                    Name = "pageToken",
                    IsRequired = true,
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
                base.RequestParameters.Add("includeCorpusRemovals", new Parameter
                {
                    Name = "includeCorpusRemovals",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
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
                base.RequestParameters.Add("includeRemoved", new Parameter
                {
                    Name = "includeRemoved",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "true",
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
                base.RequestParameters.Add("pageSize", new Parameter
                {
                    Name = "pageSize",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "100",
                    Pattern = null
                });
                base.RequestParameters.Add("restrictToMyDrive", new Parameter
                {
                    Name = "restrictToMyDrive",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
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

        /// <summary>Subscribes to changes for a user.</summary>
        public class WatchRequest : DriveBaseServiceRequest<Channel>
        {
            /// <summary>The token for continuing a previous list request on the next page. This should be set to the
            /// value of 'nextPageToken' from the previous response or to the response from the getStartPageToken
            /// method.</summary>
            [RequestParameter("pageToken", RequestParameterType.Query)]
            public virtual string PageToken
            {
                get;
                private set;
            }

            /// <summary>The shared drive from which changes will be returned. If specified the change IDs will be
            /// reflective of the shared drive; use the combined drive ID and change ID as an identifier.</summary>
            [RequestParameter("driveId", RequestParameterType.Query)]
            public virtual string DriveId
            {
                get;
                set;
            }

            /// <summary>Whether changes should include the file resource if the file is still accessible by the user at
            /// the time of the request, even when a file was removed from the list of changes and there will be no
            /// further change entries for this file.</summary>
            /// [default: false]
            [RequestParameter("includeCorpusRemovals", RequestParameterType.Query)]
            public virtual bool? IncludeCorpusRemovals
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

            /// <summary>Whether to include changes indicating that items have been removed from the list of changes,
            /// for example by deletion or loss of access.</summary>
            /// [default: true]
            [RequestParameter("includeRemoved", RequestParameterType.Query)]
            public virtual bool? IncludeRemoved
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

            /// <summary>The maximum number of changes to return per page.</summary>
            /// [default: 100]
            /// [minimum: 1]
            /// [maximum: 1000]
            [RequestParameter("pageSize", RequestParameterType.Query)]
            public virtual int? PageSize
            {
                get;
                set;
            }

            /// <summary>Whether to restrict the results to changes inside the My Drive hierarchy. This omits changes to
            /// files such as those in the Application Data folder or shared files which have not been added to My
            /// Drive.</summary>
            /// [default: false]
            [RequestParameter("restrictToMyDrive", RequestParameterType.Query)]
            public virtual bool? RestrictToMyDrive
            {
                get;
                set;
            }

            /// <summary>A comma-separated list of spaces to query within the user corpus. Supported values are 'drive',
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
            public override string RestPath => "changes/watch";

            /// <summary>Constructs a new Watch request.</summary>
            public WatchRequest(IClientService service, Channel body, string pageToken)
                : base(service)
            {
                PageToken = pageToken;
                Body = body;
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
                base.RequestParameters.Add("pageToken", new Parameter
                {
                    Name = "pageToken",
                    IsRequired = true,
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
                base.RequestParameters.Add("includeCorpusRemovals", new Parameter
                {
                    Name = "includeCorpusRemovals",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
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
                base.RequestParameters.Add("includeRemoved", new Parameter
                {
                    Name = "includeRemoved",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "true",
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
                base.RequestParameters.Add("pageSize", new Parameter
                {
                    Name = "pageSize",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "100",
                    Pattern = null
                });
                base.RequestParameters.Add("restrictToMyDrive", new Parameter
                {
                    Name = "restrictToMyDrive",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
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

        private const string Resource = "changes";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public ChangesResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Gets the starting pageToken for listing future changes.</summary>
        public virtual GetStartPageTokenRequest GetStartPageToken()
        {
            return new GetStartPageTokenRequest(service);
        }

        /// <summary>Lists the changes for a user or shared drive.</summary>
        /// <param name="pageToken">The token for continuing a previous list request on the next page. This should be set to the
        /// value of 'nextPageToken' from the previous response or to the response from the getStartPageToken
        /// method.</param>
        public virtual ListRequest List(string pageToken)
        {
            return new ListRequest(service, pageToken);
        }

        /// <summary>Subscribes to changes for a user.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="pageToken">The token for continuing a previous list request on the next page. This should be set to the
        /// value of 'nextPageToken' from the previous response or to the response from the getStartPageToken
        /// method.</param>
        public virtual WatchRequest Watch(Channel body, string pageToken)
        {
            return new WatchRequest(service, body, pageToken);
        }
    }
}
