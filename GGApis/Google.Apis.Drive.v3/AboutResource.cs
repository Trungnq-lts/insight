using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "about" collection of methods.</summary>
    public class AboutResource
    {
        /// <summary>Gets information about the user, the user's Drive, and system capabilities.</summary>
        public class GetRequest : DriveBaseServiceRequest<About>
        {
            /// <summary>Gets the method name.</summary>
            public override string MethodName => "get";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "GET";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "about";

            /// <summary>Constructs a new Get request.</summary>
            public GetRequest(IClientService service)
                : base(service)
            {
                InitParameters();
            }

            /// <summary>Initializes Get parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
            }
        }

        private const string Resource = "about";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public AboutResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Gets information about the user, the user's Drive, and system capabilities.</summary>
        public virtual GetRequest Get()
        {
            return new GetRequest(service);
        }
    }
}
