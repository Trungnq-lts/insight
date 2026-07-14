using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IChiTietMonHocService
    {
        public IQueryable<ChiTietMonHoc> GetChiTietMonHoc(string keywords, int? monHocId = null);
        public Task<ChiTietMonHoc> GetChiTietMonHocById(int id);
        public Task CreateChiTietMonHoc(ChiTietMonHoc chiTietMonHoc);
        public Task UpdateChiTietMonHoc(ChiTietMonHoc chiTietMonHoc);
        public Task DeleteChiTietMonHoc(int id);
        public IQueryable<ChiTietMonHoc> GetChiTietMonHocHocVien(int hocVienId, int dangKyHocId, int monHocId);
    }
}