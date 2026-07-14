using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IBaiDauService
    {
        public IQueryable<BaiDau> GetBaiDau(string keywords);
        public Task<BaiDau> GetBaiDauById(int id);
        public Task CreateBaiDau(BaiDau BaiDau);
        public Task UpdateBaiDau(BaiDau BaiDau);
        public Task DeleteBaiDau(int id);
    }
}