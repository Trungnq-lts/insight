using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IPlexService
    {
        public Task<Entities.VideoPlayer.PlexAccount> Login();
        //public Task<PlexMediaContainer> GetMedia();
    }
}