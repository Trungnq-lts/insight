using CMS.Core.Entities;
using CMS.Core.Entities.Media;
using CMS.Core.SharedKernel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ILamBaiTapService
    {
        public IQueryable<LamBaiTap> GetLamBaiTap(string keywords);
        public IQueryable<LamBaiTap> GetLamBaiTapHocVien(int hocVienId, int dangKyHocId, int monHocId, int? chiTietMonId = null, int? tinhTrang = null, int? laBatBuoc = null, bool isAdmin = false);
        public Task<LamBaiTap> GetLamBaiTapById(int id);
        public Task CreateLamBaiTap(LamBaiTap lamBaiTap);
        public Task UpdateLamBaiTap(LamBaiTap lamBaiTap);
        public Task DeleteLamBaiTap(int id);
        public Task DeleteLamBaiTapByHocVienId(int hocVienId);
        #region Học viên làm bài
        public Task<ServiceResult> UpdateThoiGianBatDauHoc(int hocVienId, int dangKyHocId, int monHocId);
        public Task<BaiTap> GetChiTietBaiTap(int dangKyHocId, int baiTapId, int hocVienId);
        public Task<int?> GetBaiTapIdLanCan(int baiTapId, bool isPrev = true);
        public Task<string> GetBaiGiaiMau(int dangKyHocId, int baiTapId, int hocVienId, int tepYeuCauId);
        public Task<LamBaiTap> GetChiTietBaiLam(int dangKyHocId, int baiTapId, int hocVienId);
        public Task<ChiTietTepLam> GetChiTietTepLam(int dangKyHocId, int chiTietTepLamId, int hocVienId);
        public Task<ChiTietTepLam> LuuNhapChiTietTepLam(int dangKyHocId, int tepYeuCauId, string noiDungLam, int hocVienId, IEnumerable<MediaFile> mediaFiles);
        public Task<ChiTietTepLam> SubmitChiTietTepLam(int dangKyHocId, int tepYeuCauId, string noiDungLam, int hocVienId, IEnumerable<MediaFile> mediaFiles);
        public Task ReviewChiTietTepLam(int chiTietTepLamId, string nhanXet, bool ketQua, int troGiangId);
        public Task UpdateLamBaiTapDung(int hocVienId, int dangKyHocId, int monHocId, List<int> danhSachBaiTapId);
        public Task GiaHanThoiGianMonHoc(TienDoHoc tienDoHoc);
        public Task DeleteFile(int fileId);
        #endregion
    }
}