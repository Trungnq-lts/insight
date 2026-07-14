using Microsoft.ApplicationInsights.AspNetCore.TelemetryInitializers;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.AspNetCore.Http;

namespace CMS.Web.Filters
{
    public class TelemetryEnrichment : TelemetryInitializerBase
    {
        public TelemetryEnrichment(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }

        protected override void OnInitializeTelemetry(HttpContext platformContext, RequestTelemetry requestTelemetry, ITelemetry telemetry)
        {
            telemetry.Context.User.AuthenticatedUserId =
                platformContext.User?.Identity.Name ?? string.Empty;
            if (!telemetry.Context.GlobalProperties.ContainsKey("RemoteIp"))
            {
                telemetry.Context.GlobalProperties.Add("RemoteIp", platformContext.Connection.RemoteIpAddress.ToString());
            }
            if (!telemetry.Context.GlobalProperties.ContainsKey("LocalIp"))
            {
                telemetry.Context.GlobalProperties.Add("LocalIp", platformContext.Connection.LocalIpAddress.ToString());
            }
        }
    }
}
