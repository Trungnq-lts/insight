using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IKhoaHocService
    {
        public IQueryable<KhoaHoc> GetKhoaHoc(string keywords, int? trungTamId = null, bool? hienThiTrongDangKy = null);
        public IQueryable<KhoaHoc> GetKhoaHocX(string keywords, int? trungTamId = null);
        public Task<KhoaHoc> GetKhoaHocById(int id);
        public Task<KhoaHoc> GetKhoaHocByDangKyHocId(int dangKyHocId);
        public Task<KhoaHoc> GetKhoaHocHocVien(int hocVienId, int dangKyHocId);
        public IQueryable<DangKyHoc> GetDanhSachKhoaHocHocVien(int hocVienId, bool? isActive = null, int? trungTamId = null);
        public IQueryable<DangKyHoc> GetDanhSachKhoaHocHocVienChuaDangKy(int hocVienId, int? trungTamId = null);
        public Task<KhoaHoc> GetGiamSatKhoaHoc(int dangkyhocId);
        public Task CreateKhoaHoc(KhoaHoc khoaHoc);
        public Task UpdateKhoaHoc(KhoaHoc khoaHoc);
        public Task DeleteKhoaHoc(int id);
        IQueryable<HocLieuChiTietMon> GetHocLieuMon(int chiTietMonHocId, int dangKyHocId, int hocVienId, string keywords);
        public int CalTyLeHoanThanh(DangKyHoc dangKyHoc);
    }
}