using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services
{
    public interface ITrangThaiHocVienService
    {
        IQueryable<TrangThaiHocVien> GetTrangThaiHocVien(string keywords = null, int? trangThaiId = null, int? hocVienId = null);
        Task<TrangThaiHocVien> GetTrangThaiHocVienById(int id);
        Task CreateTrangThaiHocVien(TrangThaiHocVien trangThaiHocVien);
        Task UpdateTrangThaiHocVien(TrangThaiHocVien trangThaiHocVien);
        Task DeleteTrangThaiHocVien(int id);
    }
}
