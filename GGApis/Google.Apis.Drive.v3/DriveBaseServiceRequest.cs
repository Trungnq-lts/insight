using Google.Apis.Discovery;
using Google.Apis.Requests;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Drive.v3
{
    /// <summary>A base abstract class for Drive requests.</summary>
    public abstract class DriveBaseServiceRequest<TResponse> : ClientServiceRequest<TResponse>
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

        /// <summary>API key. Your API key identifies your project and provides you with API access, quota, and reports.
        /// Required unless you provide an OAuth 2.0 token.</summary>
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

        /// <summary>Constructs a new DriveBaseServiceRequest instance.</summary>
        protected DriveBaseServiceRequest(IClientService service)
            : base(service)
        {
        }

        /// <summary>Initializes Drive parameter list.</summary>
        protected override void InitParameters()
        {
            base.InitParameters();
            base.RequestParameters.Add("alt", new Parameter
            {
                Name = "alt",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = "json",
                Pattern = null
            });
            base.RequestParameters.Add("fields", new Parameter
            {
                Name = "fields",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null
            });
            base.RequestParameters.Add("key", new Parameter
            {
                Name = "key",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null
            });
            base.RequestParameters.Add("oauth_token", new Parameter
            {
                Name = "oauth_token",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null
            });
            base.RequestParameters.Add("prettyPrint", new Parameter
            {
                Name = "prettyPrint",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = "true",
                Pattern = null
            });
            base.RequestParameters.Add("quotaUser", new Parameter
            {
                Name = "quotaUser",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null
            });
            base.RequestParameters.Add("userIp", new Parameter
            {
                Name = "userIp",
                IsRequired = false,
                ParameterType = "query",
                DefaultValue = null,
                Pattern = null
            });
        }
    }
}
