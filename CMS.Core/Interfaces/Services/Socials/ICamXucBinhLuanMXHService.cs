using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ICamXucBinhLuanMXHService
    {
        public IQueryable<CamXucBinhLuanMXH> GetCamXucBinhLuanMXH(string keywords);
        public Task<CamXucBinhLuanMXH> GetCamXucBinhLuanMXHById(int id);
        public Task CreateCamXucBinhLuanMXH(CamXucBinhLuanMXH camXucBinhLuanMXH);
        public Task UpdateCamXucBinhLuanMXH(CamXucBinhLuanMXH camXucBinhLuanMXH);
        public Task DeleteCamXucBinhLuanMXH(int id);
    }
}