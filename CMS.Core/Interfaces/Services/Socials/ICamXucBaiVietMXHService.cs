using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ICamXucBaiVietMXHService
    {
        public IQueryable<CamXucBaiVietMXH> GetCamXucBaiVietMXH(string keywords);
        public Task<CamXucBaiVietMXH> GetCamXucBaiVietMXHById(int id);
        public Task<CamXucBaiVietMXH> CreateCamXucBaiVietMXH(CamXucBaiVietMXH camXucBaiVietMXH, int baiVietId, int taiKhoanId);
        public Task UpdateCamXucBaiVietMXH(CamXucBaiVietMXH camXucBaiVietMXH);
        public Task DeleteCamXucBaiVietMXH(int id);
    }
}