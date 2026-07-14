using CMS.Core.SharedKernel;

namespace CMS.Core.Entities.VideoPlayer
{
    public class PlexAccount : BaseEntity
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string AuthenticationToken { get; set; }
        public string ServerName { get; set; }
        public string AccessToken { get; set; }
        public string ServerFullUri { get; set; }
        public bool IsDefault { get; set; }
    }
}
