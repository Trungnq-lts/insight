using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class VongDauDTO
    {
        public int Id { get; set; }
        public int GiaiDauID { get; set; }
        public int LuatTinhDiemID { get; set; }
        public int ThuTu { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string MoTa { get; set; }
        public double DiemDauVao { get; set; }
        public double EloDauVao { get; set; }
        public IEnumerable<BaiThiDauDTO> BaiThiDau { get; set; }

        public static VongDauDTO FromEntity(VongDau item)
        {
            return new VongDauDTO()
            {
                Id = item.Id,
                GiaiDauID = item.GiaiDauID,
                LuatTinhDiemID = item.LuatTinhDiemID,
                ThuTu = item.ThuTu,
                ThoiGianBatDau = item.ThoiGianBatDau,
                ThoiGianKetThuc = item.ThoiGianKetThuc,
                MoTa = item.MoTa,
                DiemDauVao = item.DiemDauVao,
                EloDauVao = item.EloDauVao,
                BaiThiDau = item.BaiThiDau == null ? null : item.BaiThiDau.Select(BaiThiDauDTO.FromEntity)
            };
        }

        public VongDau ToEntity()
        {
            return new VongDau()
            {
                Id = this.Id,
                GiaiDauID = this.GiaiDauID,
                LuatTinhDiemID = this.LuatTinhDiemID,
                ThuTu = this.ThuTu,
                ThoiGianBatDau = this.ThoiGianBatDau,
                ThoiGianKetThuc = this.ThoiGianKetThuc,
                MoTa = this.MoTa,
                DiemDauVao = this.DiemDauVao,
                EloDauVao = this.EloDauVao,
                BaiThiDau = this.BaiThiDau.Select(c => c.ToEntity())
            };
        }
    }
}
