using CMS.Core.Entities;
using System.Collections.Generic;
namespace CMS.Web.ApiModels
{
    public class TaiKhoanMXHDTO
    {
        public int Id { get; set; }
        public int? HocVienId { get; set; }
        public int? NhanVienId { get; set; }
        public string LinkAnhDaiDien { get; set; }
        public string LinkAnhBia { get; set; }
        public string BietDanh { get; set; }
        public string TieuSuCaNhan { get; set; }
        public string TenTaiKhoan { get; set; }
        public HocVienDTO HocVien { get; set; }
        public IEnumerable<BaiVietMXHDTO> BaiVietMXH { get; set; }
        public IEnumerable<BinhLuanBaiVietMXHDTO> BinhLuanBaiVietMXH { get; set; }
        public IEnumerable<CamXucBaiVietMXHDTO> CamXucBaiVietMXH { get; set; }
        public IEnumerable<CamXucBinhLuanMXHDTO> CamXucBinhLuanMXH { get; set; }
        public static TaiKhoanMXHDTO FromEntity(TaiKhoanMXH item)
        {
            return new TaiKhoanMXHDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                LinkAnhDaiDien = item.LinkAnhDaiDien,
                LinkAnhBia = item.LinkAnhBia,
                BietDanh = item.BietDanh,
                TieuSuCaNhan = item.TieuSuCaNhan,
                TenTaiKhoan = item.TenTaiKhoan,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
            };
        }
        public TaiKhoanMXH ToEntity()
        {
            return new TaiKhoanMXH()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                LinkAnhDaiDien = this.LinkAnhDaiDien,
                LinkAnhBia = this.LinkAnhBia,
                BietDanh = this.BietDanh,
                TieuSuCaNhan = this.TieuSuCaNhan,
                TenTaiKhoan = this.TenTaiKhoan,
            };
        }
    }
}