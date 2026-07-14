using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;

namespace Google.Apis.Drive.v3
{
    /// <summary>The "channels" collection of methods.</summary>
    public class ChannelsResource
    {
        /// <summary>Stop watching resources through this channel</summary>
        public class StopRequest : DriveBaseServiceRequest<string>
        {
            /// <summary>Gets or sets the body of this request.</summary>
            private Channel Body
            {
                get;
                set;
            }

            /// <summary>Gets the method name.</summary>
            public override string MethodName => "stop";

            /// <summary>Gets the HTTP method.</summary>
            public override string HttpMethod => "POST";

            /// <summary>Gets the REST path.</summary>
            public override string RestPath => "channels/stop";

            /// <summary>Constructs a new Stop request.</summary>
            public StopRequest(IClientService service, Channel body)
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

            /// <summary>Initializes Stop parameter list.</summary>
            protected override void InitParameters()
            {
                base.InitParameters();
            }
        }

        private const string Resource = "channels";

        /// <summary>The service which this resource belongs to.</summary>
        private readonly IClientService service;

        /// <summary>Constructs a new resource.</summary>
        public ChannelsResource(IClientService service)
        {
            this.service = service;
        }

        /// <summary>Stop watching resources through this channel</summary>
        /// <param name="body">The body of the request.</param>
        public virtual StopRequest Stop(Channel body)
        {
            return new StopRequest(service, body);
        }
    }
}
