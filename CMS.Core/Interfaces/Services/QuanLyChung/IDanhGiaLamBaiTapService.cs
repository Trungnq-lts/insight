using CMS.Core.DTOs;
using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services
{
    public interface IDanhGiaLamBaiTapService
    {
        IQueryable<DanhGiaLamBaiTap> GetDanhGiaLamBaiTap(string keywords = null);
        Task<DanhGiaLamBaiTap> GetDanhGiaLamBaiTapById(int id);
        Task CreateDanhGiaLamBaiTap(DanhGiaLamBaiTap DanhGiaLamBaiTap);
        Task UpdateDanhGiaLamBaiTap(DanhGiaLamBaiTap DanhGiaLamBaiTap);
        Task DeleteDanhGiaLamBaiTap(int id);
        Task<object> DanhGiaAllLamBaiTap();
        Task<TongHopDanhGiaLamBaiTapDTO> TongHopDanhGiaLamBaiTap(int hocVienId);
        Task<List<TongHopDanhGiaLamBaiTapKhoaHocDTO>> TongHopDanhGiaLamBaiTapKhoaHoc(int hocVienId);
        Task<List<TongHopDanhGiaLamBaiTapMonHocDTO>> TongHopDanhGiaLamBaiTapMonHoc(int hocVienId);
        Task<List<TongHopDanhGiaLamBaiTapWeekDTO>> TongHopDanhGiaLamBaiTapWeek(int hocVienId);
        Task<List<TongHopDanhGiaLamBaiTapMonthDTO>> TongHopDanhGiaLamBaiTapMonth(int hocVienId);
        Task<object> DanhGiaLamBaiTapForHocVien(int hocVienId);
    }
}
