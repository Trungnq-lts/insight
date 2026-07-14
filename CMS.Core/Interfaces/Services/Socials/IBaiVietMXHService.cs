using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IBaiVietMXHService
    {
        public IQueryable<BaiVietMXH> GetBaiVietMXH(string keywords);
        public IQueryable<BaiVietMXH> GetBaiVietMXHByTKMXH(int taiKhoanMXHId);
        public Task<BaiVietMXH> GetBaiVietMXHById(int id);
        public Task CreateBaiVietMXH(BaiVietMXH baiVietMXH, int taiKhoanMXHId);
        public Task UpdateBaiVietMXH(BaiVietMXH baiVietMXH);
        public Task DeleteBaiVietMXH(int id);
        public int CountBinhLuan(int baiVietId);
    }
}