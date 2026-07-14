using CMS.Core.DTOs;
using CMS.Core.Entities;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IHocVienService
    {
        IQueryable<HocVien> GetHocVien(
                                        string keywords = null,
                                        int? trungTamId = null,
                                        int? khoaHocId = null,
                                        int? lopHocId = null,
                                        int? trangThaiId = null,
                                        bool? goiHocChinhThuc = null,
                                        bool? hinhThucHocOnline = null,
                                        int? goiHoc = null,
                                        int? dotTuyenSinhId = null);
        IQueryable<HocVien> GetHocVienOnline(List<string> userOnlines, string keywords = null);
        Task<HocVien> GetHocVienById(int id);
        Task<ServiceResult> CreateHocVien(HocVien hocVien);
        Task<ServiceResult> CreateHocVienExternalLogin(HocVien hocVien);
        Task<ServiceResult> UpdateHocVien(HocVien hocVien);
        Task<ServiceResult> UpdateThongTinHocVien(HocVien hocVien);
        Task<ServiceResult> DeleteHocVien(int hocVienId);
        IQueryable<DiemDanhHocVien> GetLichSuDiemDanh(int hocVienId,
            int? trangThaiDiemDanh = null,
            DateTime? tuNgay = null,
            DateTime? denNgay = null);
        IQueryable<HocVien> GetDanhSachDiemDanh(
            string keywords,
            DateTime tuNgayDiemDanh,
            DateTime denNgayDiemDanh,
            int? trangThaiDiemDanh = null,
            int? caHoc = null,
            int? lopHocId = null,
            int? hinhThucHoc = null,
            int? trangThaiId = null,
            int? troGiangId = null);
        Task<bool> DiemDanhHocVien(DateTime thoiGianDiemDanh, string lyDoNghiHoc, string ghiChu, string linkAnhChungNhan, int lichHocId, int nguoiDiemDanhId, bool isOnline);
        Task<ServiceResult> DangKyTuyenSinh(HocVien hocVien);
        IQueryable<TrangThaiHocVien> GetDanhSachTrangThaiHocVien(
            int hocVienId);
        Task<ThongTinHocTapDTO> GetThongTinHocTap(int hocVienId);
        Task<int> GetMonHocHienTai(int hocVienId, int dangKyHocId);
        Task PassMonTrucTiep(int hocVienId, int dangKyHocId, int monHocId);
    }
}