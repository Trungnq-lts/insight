using CMS.Core.Enums;
using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class DiemDanhHocVien : BaseEntity
    {
        public int? MonHocId { get; set; }
        public int LichHocId { get; set; }
        public int TrangThaiDiemDanh { get; set; }
        public DateTime? ThoiGianDiemDanh { get; set; }
        public CaHoc CaHoc { get; set; }
        [MaxLength(500)]
        public string LyDoNghi { get; set; }
        public string GhiChu { get; set; }
        public int NguoiTaoId { get; set; }
        public int? NguoiCapNhatId { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public bool IsOnline { get; set; }
        public string LinkAnhChungNhan { get; set; }
        public virtual MonHoc MonHoc { get; set; }
        public virtual LichHoc LichHoc { get; set; }
        public virtual HocVien NguoiTao { get; set; }
        public virtual HocVien NguoiCapNhat { get; set; }
    }
}
