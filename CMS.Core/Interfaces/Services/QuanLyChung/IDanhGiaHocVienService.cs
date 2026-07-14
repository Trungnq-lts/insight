using CMS.Core.DTOs;
using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services
{
    public interface IDanhGiaHocVienService
    {
        IQueryable<DanhGiaHocVien> GetDanhGiaHocVien(string keywords = null);
        Task<DanhGiaHocVien> GetDanhGiaHocVienById(int id);
        Task<DanhGiaHocVien> GetDanhGiaHocVienByHocVienId(int hocVienId);
        Task CreateDanhGiaHocVien(DanhGiaHocVien DanhGiaHocVien);
        Task UpdateDanhGiaHocVien(DanhGiaHocVien DanhGiaHocVien);
        Task DeleteDanhGiaHocVien(int id);
        Task DanhGiaHocVien(int hocVienId, int tapTrungId, int maNguonId, int chiuKhoId, int tuDuyId, int damMeId, int hopTacId, int tuHocId, int tuongTacId, int gioGiacId, int suPhamId, int tocDoId, string nhanXetTroGiang, string nhanXetEdu, int month, int year);
        IQueryable<TapTrung> GetTapTrung();
        IQueryable<ChiuKho> GetChiuKho();
        IQueryable<DamMe> GetDamMe();
        IQueryable<TuHoc> GetTuHoc();
        IQueryable<GioGiac> GetGioGiac();
        IQueryable<TocDo> GetTocDo();
        IQueryable<MaNguon> GetMaNguon();
        IQueryable<TuDuy> GetTuDuy();
        IQueryable<HopTac> GetHopTac();
        IQueryable<KhaNangTuongTac> GetKhaNangTuongTac();
        IQueryable<SuPham> GetSuPham();
        Task<List<TongHopDanhGiaHocVienMonthDTO>> GetDanhGiaHocVienByHocVienIdForMonth(int hocVienId);
        Task<object> GetDanhGiaTieuChuan();
    }
}
