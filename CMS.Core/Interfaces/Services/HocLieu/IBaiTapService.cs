using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IBaiTapService
    {
        public IQueryable<BaiTap> GetBaiTap(string keywords, int? chiTietMonHocId = null, int? monHocId = null);
        public Task<BaiTap> GetBaiTapById(int id);
        public Task CreateBaiTap(BaiTap baiTap);
        public Task UpdateBaiTap(BaiTap baiTap);
        public Task DeleteBaiTap(int id);
    }
}