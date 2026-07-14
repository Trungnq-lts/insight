using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IBinhLuanBaiVietMXHService
    {
        public IQueryable<BinhLuanBaiVietMXH> GetBinhLuanBaiVietMXH(string keywords);
        public IQueryable<BinhLuanBaiVietMXH> GetBinhLuanByBaiVietMXHId(int baiVietId);
        public Task<BinhLuanBaiVietMXH> GetBinhLuanBaiVietMXHById(int id);
        public Task<BinhLuanBaiVietMXH> CreateBinhLuanBaiVietMXH(BinhLuanBaiVietMXH binhLuan, int taiKhoanMXHId);
        public Task UpdateBinhLuanBaiVietMXH(BinhLuanBaiVietMXH binhLuanBaiVietMXH);
        public Task DeleteBinhLuanBaiVietMXH(int id);
    }
}