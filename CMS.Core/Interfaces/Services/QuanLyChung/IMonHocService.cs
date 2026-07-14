using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IMonHocService
    {
        public IQueryable<MonHoc> GetMonHoc(string keywords, bool isInclude = true, int? khoaHocId = null);
        public IQueryable<MonHoc> GetMonHocHocVien(int hocVienId, int dangKyHocId);
        public Task<MonHoc> GetMonHocHocVien(int hocVienId, int dangKyHocId, int monHocId);
        public Task<MonHoc> GetMonHocById(int id);
        public Task CreateMonHoc(MonHoc monHoc);
        public Task UpdateMonHoc(MonHoc monHoc);
        public Task DeleteMonHoc(int id);
    }
}