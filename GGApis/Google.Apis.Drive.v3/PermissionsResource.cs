using Google.Apis.Discovery;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "permissions" collection of methods.</summary>
    public class PermissionsResource
    {
        /// <summary>Creates a permission for a file or shared drive.</summary>
        public class CreateRequest : DriveBaseServiceRequest<Permission>
        {
            /// <summary>The ID of the file or shared drive.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>A plain text custom message to include in the notification email.</summary>
            [RequestParameter("emailMessage", RequestParameterType.Query)]
            public virtual string EmailMessage
            {
                get;
                set;
            }

            /// <summary>Set to true to opt in to API behavior that aims for all items to have exactly one parent. This
            /// parameter will only take effect if the item is not in a shared drive. See moveToNewOwnersRoot for
            /// details.</summary>
            /// [default: false]
            [RequestParameter("enforceSingleParent", RequestParameterType.Query)]
            public virtual bool? EnforceSingleParent
            {
                get;
                set;
            }

            /// <summary>This parameter will only take effect if the item is not in a shared drive and the request is
            /// attempting to transfer the ownership of the item. When set to true, the item will be moved to the new
            /// owner's My Drive root folder and all prior parents removed. If set to false, when
            /// enforceSingleParent=true, parents are not changed. If set to false, when enforceSingleParent=false,
            /// existing parents are not changed; however, the file will be added to the new owner's My Drive root
            /// folder, unless it is already in the new owner's My Drive.</summary>
            /// [default: false]
            [RequestParameter("moveToNewOwnersRoot", RequestParameterType.Query)]
            public virtual bool? MoveToNewOwnersRoot
            {
                get;
                set;
            }

            /// <summary>Whether to send a notification email when sharing to users or groups. This defaults to true for
            /// users and groups, and is not allowed for other requests. It must not be disabled for ownership
            /// transfers.</summary>
            [RequestParameter("sendNotificationEmail", RequestParameterType.Query)]
            public virtual bool? SendNotificationEmail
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

            /// <summary>Whether to transfer ownership to the specified user and downgrade the current owner to a
            /// writer. This parameter is required as an acknowledgement of the side effect.</summary>
            /// [default: false]
            [RequestParameter("transferOwnership", RequestParameterType.Query)]
            public virtual bool? TransferOwnership
            {
                get;
                set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if the file ID parameter refers to a shared drive and the requester is an administrator of the
            /// domain to which the shared drive belongs.</summary>
            /// [default: false]
            [RequestParameter("useDomainAdminAccess", RequestParameterType.Query)]
            public virtual bool? UseDomainAdminAccess
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Permission Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "create";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/permissions";

            /// <summary>Constructs a new Create request.</summary>
            public CreateRequest(IClientService service, Permission body, string fileId)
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
                base.RequestParameters.Add("emailMessage", new Parameter
                {
                    Name = "emailMessage",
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
                base.RequestParameters.Add("moveToNewOwnersRoot", new Parameter
                {
                    Name = "moveToNewOwnersRoot",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
                    Pattern = null
                });
                base.RequestParameters.Add("sendNotificationEmail", new Parameter
                {
                    Name = "sendNotificationEmail",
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
                base.RequestParameters.Add("transferOwnership", new Parameter
                {
                    Name = "transferOwnership",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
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

        /// <summary>Deletes a permission.</summary>
        public class DeleteRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>The ID of the file or shared drive.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the permission.</summary>
            [RequestParameter("permissionId", RequestParameterType.Path)]
            public virtual string PermissionId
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

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if the file ID parameter refers to a shared drive and the requester is an administrator of the
            /// domain to which the shared drive belongs.</summary>
            /// [default: false]
            [RequestParameter("useDomainAdminAccess", RequestParameterType.Query)]
            public virtual bool? UseDomainAdminAccess
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "delete";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "DELETE";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/permissions/{permissionId}";

            /// <summary>Constructs a new Delete request.</summary>
            public DeleteRequest(IClientService service, string fileId, string permissionId)
                : base(service)
            {
                FileId = fileId;
                PermissionId = permissionId;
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
                base.RequestParameters.Add("permissionId", new Parameter
                {
                    Name = "permissionId",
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

        /// <summary>Gets a permission by ID.</summary>
        public class GetRequest : DriveBaseServiceRequest<Permission>
        {
            /// <summary>The ID of the file.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the permission.</summary>
            [RequestParameter("permissionId", RequestParameterType.Path)]
            public virtual string PermissionId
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

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if the file ID parameter refers to a shared drive and the requester is an administrator of the
            /// domain to which the shared drive belongs.</summary>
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
            public override string RestPath => "files/{fileId}/permissions/{permissionId}";

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service, string fileId, string permissionId)
                : base(service)
            {
                FileId = fileId;
                PermissionId = permissionId;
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
                base.RequestParameters.Add("permissionId", new Parameter
                {
                    Name = "permissionId",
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

        /// <summary>Lists a file's or shared drive's permissions.</summary>
        public class ListRequest : DriveBaseServiceRequest<PermissionList>
        {
            /// <summary>The ID of the file or shared drive.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The maximum number of permissions to return per page. When not set for files in a shared drive,
            /// at most 100 results will be returned. When not set for files that are not in a shared drive, the entire
            /// list will be returned.</summary>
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

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if the file ID parameter refers to a shared drive and the requester is an administrator of the
            /// domain to which the shared drive belongs.</summary>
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
            public override string RestPath => "files/{fileId}/permissions";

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
                    DefaultValue = null,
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

        /// <summary>Updates a permission with patch semantics.</summary>
        public class UpdateRequest : DriveBaseServiceRequest<Permission>
        {
            /// <summary>The ID of the file or shared drive.</summary>
            [RequestParameter("fileId", RequestParameterType.Path)]
            public virtual string FileId
            {
                get;
                private set;
            }

            /// <summary>The ID of the permission.</summary>
            [RequestParameter("permissionId", RequestParameterType.Path)]
            public virtual string PermissionId
            {
                get;
                private set;
            }

            /// <summary>Whether to remove the expiration date.</summary>
            /// [default: false]
            [RequestParameter("removeExpiration", RequestParameterType.Query)]
            public virtual bool? RemoveExpiration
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

            /// <summary>Whether to transfer ownership to the specified user and downgrade the current owner to a
            /// writer. This parameter is required as an acknowledgement of the side effect.</summary>
            /// [default: false]
            [RequestParameter("transferOwnership", RequestParameterType.Query)]
            public virtual bool? TransferOwnership
            {
                get;
                set;
            }

            /// <summary>Issue the request as a domain administrator; if set to true, then the requester will be granted
            /// access if the file ID parameter refers to a shared drive and the requester is an administrator of the
            /// domain to which the shared drive belongs.</summary>
            /// [default: false]
            [RequestParameter("useDomainAdminAccess", RequestParameterType.Query)]
            public virtual bool? UseDomainAdminAccess
            {
                get;
                set;
            }

            /// <summary>Gets or sets the body of this request.</summary>
            private Permission Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "update";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "PATCH";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "files/{fileId}/permissions/{permissionId}";

            /// <summary>Constructs a new Update request.</summary>
            public UpdateRequest(IClientService service, Permission body, string fileId, string permissionId)
                : base(service)
            {
                FileId = fileId;
                PermissionId = permissionId;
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
                base.RequestParameters.Add("permissionId", new Parameter
                {
                    Name = "permissionId",
                    IsRequired = true,
                    ParameterType = "path",
                    DefaultValue = null,
                    Pattern = null
                });
                base.RequestParameters.Add("removeExpiration", new Parameter
                {
                    Name = "removeExpiration",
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
                base.RequestParameters.Add("transferOwnership", new Parameter
                {
                    Name = "transferOwnership",
                    IsRequired = false,
                    ParameterType = "query",
                    DefaultValue = "false",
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

        private const string Resource = "permissions";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public PermissionsResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Creates a permission for a file or shared drive.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file or shared drive.</param>
        public virtual CreateRequest Create(Permission body, string fileId)
        {
            return new CreateRequest(service, body, fileId);
        }

        /// <summary>Deletes a permission.</summary>
        /// <param name="fileId">The ID of the file or shared drive.</param>
        /// <param name="permissionId">The ID of the
        /// permission.</param>
        public virtual DeleteRequest Delete(string fileId, string permissionId)
        {
            return new DeleteRequest(service, fileId, permissionId);
        }

        /// <summary>Gets a permission by ID.</summary>
        /// <param name="fileId">The ID of the file.</param>
        /// <param name="permissionId">The ID of the
        /// permission.</param>
        public virtual GetRequest Get(string fileId, string permissionId)
        {
            return new GetRequest(service, fileId, permissionId);
        }

        /// <summary>Lists a file's or shared drive's permissions.</summary>
        /// <param name="fileId">The ID of the file or shared drive.</param>
        public virtual ListRequest List(string fileId)
        {
            return new ListRequest(service, fileId);
        }

        /// <summary>Updates a permission with patch semantics.</summary>
        /// <param name="body">The body of the request.</param>
        /// <param name="fileId">The ID of the file or shared drive.</param>
        /// <param name="permissionId">The ID of the
        /// permission.</param>
        public virtual UpdateRequest Update(Permission body, string fileId, string permissionId)
        {
            return new UpdateRequest(service, body, fileId, permissionId);
        }
    }
}
