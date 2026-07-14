using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IDangKyHocService
    {
        public IQueryable<DangKyHoc> GetDangKyHoc(string keywords);
        public IQueryable<DangKyHoc> GetGiamSatHocVien(
            int? trungTamId = null,
            string tenHocVien = null,
            int? khoaHocId = null,
            Enums.CaHoc? caHoc = null,
            int? tinhTrangBaiTap = null,
            int? lopHocId = null,
            int? baiTapDaLamTu = null,
            int? baiTapDaLamDen = null,
            int? trangThaiId = null,
            int? troGiangId = null);
        public IQueryable<HocVien> GetPhanCongHocVien(
        int? trungTamId,
        int? khoaHocId,
           Enums.CaHoc? ca);
        public Task<DangKyHoc> GetDangKyHocById(int id);
        public Task CreateDangKyHoc(DangKyHoc dangKyHoc);
        public Task UpdateDangKyHoc(DangKyHoc dangKyHoc);
        public Task DeleteDangKyHoc(int id);
    }
}