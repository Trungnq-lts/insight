using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class LichSuTruyCapDTO
    {
        public int Id { get; set; }
        public int HocVienId { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string ClientIpAddress { get; set; }
        public string Browser { get; set; }
        public HocVienDTO HocVien { get; set; }
        public static LichSuTruyCapDTO FromEntity(LichSuTruyCap item)
        {
            return new LichSuTruyCapDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                ThoiGianBatDau = item.ThoiGianBatDau,
                ThoiGianKetThuc = item.ThoiGianKetThuc,
                ClientIpAddress = item.ClientIpAddress,
                Browser = item.Browser,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
            };
        }
        public LichSuTruyCap ToEntity()
        {
            return new LichSuTruyCap()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                ThoiGianBatDau = this.ThoiGianBatDau,
                ThoiGianKetThuc = this.ThoiGianKetThuc,
                ClientIpAddress = this.ClientIpAddress,
                Browser = this.Browser,
                HocVien = this.HocVien?.ToEntity(),
            };
        }
    }
}