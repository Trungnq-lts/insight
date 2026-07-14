using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class GiaiDauDTO
    {
        public int Id { get; set; }
        public int TheThucThiDauID { get; set; }
        public string TenGiaiDau { get; set; }
        public string HinhAnh { get; set; }
        public string MoTaNgan { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string DieuLe { get; set; }
        public int SoVong { get; set; }
        public int GioiHanSoDoiThu { get; set; }
        public int GioiHanElo { get; set; }
        public string TrangThai { get; set; }
        public IEnumerable<NgonNguDauDTO> NgonNguDau { get; set; }
        public IEnumerable<VongDauDTO> VongDau { get; set; }

        public static GiaiDauDTO FromEntity(GiaiDau giaiDau)
        {
            return new GiaiDauDTO
            {
                Id = giaiDau.Id,
                TheThucThiDauID = giaiDau.TheThucThiDauID,
                TenGiaiDau = giaiDau.TenGiaiDau,
                HinhAnh = giaiDau.HinhAnh,
                MoTaNgan = giaiDau.MoTaNgan,
                ThoiGianBatDau = giaiDau.ThoiGianBatDau,
                ThoiGianKetThuc = giaiDau.ThoiGianKetThuc,
                DieuLe = giaiDau.DieuLe,
                SoVong = giaiDau.SoVong,
                GioiHanSoDoiThu = giaiDau.GioiHanSoDoiThu,
                GioiHanElo = giaiDau.GioiHanElo,
                TrangThai = giaiDau.TrangThai,
                NgonNguDau = giaiDau.NgonNguDau == null ? null : giaiDau.NgonNguDau.Select(NgonNguDauDTO.FromEntity),
                VongDau = giaiDau.VongDau == null ? null : giaiDau.VongDau.Select(VongDauDTO.FromEntity)
            };
        }

        public GiaiDau ToEntity()
        {
            return new GiaiDau
            {
                Id = this.Id,
                TheThucThiDauID = this.TheThucThiDauID,
                TenGiaiDau = this.TenGiaiDau,
                HinhAnh = this.HinhAnh,
                MoTaNgan = this.MoTaNgan,
                ThoiGianBatDau = this.ThoiGianBatDau,
                ThoiGianKetThuc = this.ThoiGianKetThuc,
                DieuLe = this.DieuLe,
                SoVong = this.SoVong,
                GioiHanSoDoiThu = this.GioiHanSoDoiThu,
                GioiHanElo = this.GioiHanElo,
                TrangThai = this.TrangThai,
                NgonNguDau = this.NgonNguDau.Select(x => x.ToEntity()),
            };
        }
    }
}
