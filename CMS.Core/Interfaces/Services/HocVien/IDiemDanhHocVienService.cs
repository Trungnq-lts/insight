using CMS.Core.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IDiemDanhHocVienService
    {
        public IQueryable<DiemDanhHocVien> GetDiemDanhHocVien(string keywords, DateTime? ngayDiemDanh = null, int? caHoc = null);
        public Task<DiemDanhHocVien> GetDiemDanhHocVienById(int id);
        public Task CreateDiemDanhHocVien(DiemDanhHocVien diemDanhHocVien);
        public Task UpdateDiemDanhHocVien(DiemDanhHocVien diemDanhHocVien);
        public Task DeleteDiemDanhHocVien(int id);
    }
}