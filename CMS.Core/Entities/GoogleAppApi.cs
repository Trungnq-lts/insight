using CMS.Core.Features;
using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class GoogleAppApi : BaseEntity, IActivatable
    {
        public string AppName { get; set; }
        public string ClientId { get; set; }

        public string ClientSecret { get; set; }

        public bool IsActive { get; set; }
    }
}
