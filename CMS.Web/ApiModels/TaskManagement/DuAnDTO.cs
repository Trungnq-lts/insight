using CMS.Core.Entities.TaskManagement;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class DuAnDTO
    {
        public int Id { get; set; }
        public string TenDuAn { get; set; }
        public DateTime? ThoiGianTao { get; set; }
        public DateTime? ThoiGianCapNhat { get; set; }
        public DateTime? ThoiGianHetHan { get; set; }
        public string? MoTa { get; set; }
        public int? SoThuTu { get; set; }
        public int? SoLuongThanhVien { get; set; }
        public IEnumerable<TrangThaiDuAnDTO> TrangThaiDuAn { get; set; }
        public IEnumerable<CongViecDTO> CongViec { get; set; }
        public static DuAnDTO FromEntity(DuAn item)
        {
            return new DuAnDTO()
            {
                Id = item.Id,
                TenDuAn = item.TenDuAn,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                MoTa = item.MoTa,
                ThoiGianHetHan = item.ThoiGianHetHan != null ? item.ThoiGianHetHan : null,
                TrangThaiDuAn = item.TrangThaiDuAn?.Select(x => TrangThaiDuAnDTO.FromEntity(x)),
                CongViec = item.CongViec?.Select(x => CongViecDTO.FromEntity(x))
            };
        }
        public DuAn ToEntity()
        {
            return new DuAn()
            {
                Id = this.Id,
                TenDuAn = this.TenDuAn,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
                ThoiGianHetHan = this.ThoiGianHetHan,
                MoTa = this.MoTa
            };
        }
    }
}
