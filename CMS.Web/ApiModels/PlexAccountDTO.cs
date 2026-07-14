using CMS.Core.Entities.VideoPlayer;
namespace CMS.Web.ApiModels
{
    public class PlexAccountDTO
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string AuthenticationToken { get; set; }
        public string ServerName { get; set; }
        public string AccessToken { get; set; }
        public string ServerFullUri { get; set; }
        public bool IsDefault { get; set; }
        public static PlexAccountDTO FromEntity(PlexAccount item)
        {
            return new PlexAccountDTO()
            {
                Id = item.Id,
                Username = item.Username,
                Password = item.Password,
                AuthenticationToken = item.AuthenticationToken,
                ServerName = item.ServerName,
                AccessToken = item.AccessToken,
                ServerFullUri = item.ServerFullUri,
                IsDefault = item.IsDefault,
            };
        }
        public PlexAccount ToEntity()
        {
            return new PlexAccount()
            {
                Id = this.Id,
                Username = this.Username,
                Password = this.Password,
                AuthenticationToken = this.AuthenticationToken,
                ServerName = this.ServerName,
                AccessToken = this.AccessToken,
                ServerFullUri = this.ServerFullUri,
                IsDefault = this.IsDefault,
            };
        }
    }
}