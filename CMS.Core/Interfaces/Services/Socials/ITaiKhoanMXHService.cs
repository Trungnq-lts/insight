using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ITaiKhoanMXHService
    {
        public IQueryable<TaiKhoanMXH> GetTaiKhoanMXH(string keywords);
        public Task<TaiKhoanMXH> GetTaiKhoanMXHById(int id);
        public Task CreateTaiKhoanMXH(TaiKhoanMXH taiKhoanMXH);
        public Task UpdateTaiKhoanMXH(TaiKhoanMXH taiKhoanMXH);
        public Task DeleteTaiKhoanMXH(int id);
        public Task DeleteTaiKhoanMXHByHocVienId(int hocVienId);
    }
}