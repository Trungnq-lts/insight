using CMS.Core.Entities.TaskManagement;
using System;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class LichSuChiTietCongViecDTO
    {
        public int Id { get; set; }
        public int? TrangThaiId { get; set; }
        public int? ChiTietCongViecId { get; set; }
        public int? ThanhVienDuAnId { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public int? SoLuongThanhVien { get; set; }
        public int? ThuTu { get; set; }
        public string GhiChu { get; set; }
        public TrangThaiDTO TrangThai { get; set; }
        public ChiTietCongViecDTO ChiTietCongViec { get; set; }
        public ThanhVienDuAnDTO ThanhVienDuAn { get; set; }
        public static LichSuChiTietCongViecDTO FromEntity(LichSuChiTietCongViec item)

        {
            return new LichSuChiTietCongViecDTO()
            {
                Id = item.Id,
                TrangThaiId = item.TrangThaiId,
                ChiTietCongViecId = item.ChiTietCongViecId,
                ThanhVienDuAnId = item.ThanhVienDuAnId,
                NgayCapNhat = item.NgayCapNhat,
                ThuTu = item.ThuTu,
                GhiChu = item.GhiChu,
                TrangThai = item.TrangThai != null ? TrangThaiDTO.FromEntity(item.TrangThai) : null,
                ChiTietCongViec = item.ChiTietCongViec != null ? ChiTietCongViecDTO.FromEntity(item.ChiTietCongViec) : null,
                ThanhVienDuAn = item.ThanhVienDuAn != null ? ThanhVienDuAnDTO.FromEntity(item.ThanhVienDuAn) : null,

            };
        }
        public LichSuChiTietCongViec ToEntity()
        {
            return new LichSuChiTietCongViec()
            {
                Id = this.Id,
                TrangThaiId = this.TrangThaiId,
                ChiTietCongViecId = this.ChiTietCongViecId,
                ThanhVienDuAnId = this.ThanhVienDuAnId,
                NgayCapNhat = this.NgayCapNhat,
                ThuTu = this.ThuTu,
                GhiChu = this.GhiChu
            };
        }
    }
}
