using CMS.Core.Entities;
using System;

namespace CMS.Web.ApiModels
{
    public class DuVongDauDTO
    {
        public int Id { get; set; }
        public int VongDauID { get; set; }
        public int DoiThuID { get; set; }
        public int NgonNguLapTrinhID { get; set; }
        public DateTime ThoiGianVao { get; set; }
        public DateTime ThoiGianDen { get; set; }
        public double DiemSoTong { get; set; }
        public int SoBaiLam { get; set; }
        public int TongSoBai { get; set; }

        public static DuVongDauDTO FromEntity(DuVongDau duVongDau)
        {
            return new DuVongDauDTO
            {
                Id = duVongDau.Id,
                VongDauID = duVongDau.VongDauID,
                DoiThuID = duVongDau.DoiThuID,
                NgonNguLapTrinhID = duVongDau.NgonNguLapTrinhID,
                ThoiGianVao = duVongDau.ThoiGianVao,
                ThoiGianDen = duVongDau.ThoiGianDen,
                DiemSoTong = duVongDau.DiemSoTong,
                SoBaiLam = duVongDau.SoBaiLam,
                TongSoBai = duVongDau.TongSoBai,
            };
        }

        public DuVongDau ToEntity()
        {
            return new DuVongDau
            {
                Id = this.Id,
                VongDauID = this.VongDauID,
                DoiThuID = this.DoiThuID,
                NgonNguLapTrinhID = this.NgonNguLapTrinhID,
                ThoiGianVao = this.ThoiGianVao,
                ThoiGianDen = this.ThoiGianDen,
                DiemSoTong = this.DiemSoTong,
                SoBaiLam = this.SoBaiLam,
                TongSoBai = this.TongSoBai,
            };
        }
    }
}
