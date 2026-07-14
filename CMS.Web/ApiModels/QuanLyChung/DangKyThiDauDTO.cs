using CMS.Core.Entities.ThiDau;
using System;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class DangKyThiDauDTO
    {
        public int Id { get; set; }
        public DateTime NgayDangKy { get; set; }
        public string TenThiDau { get; set; }
        public string Avatar { get; set; }
        public string Gmail { get; set; }
        public string FBAccountID { get; set; }
        public string SDT { get; set; }
        public int SinhNam { get; set; }
        public string NangLucLapTrinh { get; set; }
        public string NgonNguLapTrinh { get; set; }
        public string HocTruongHoc { get; set; }
        public string NgheNghiep { get; set; }
        public string MongMuon { get; set; }

        public static DangKyThiDauDTO FromEntity(DangKyThiDau dangKyThiDau)
        {
            return new DangKyThiDauDTO
            {
                Id = dangKyThiDau.Id,
                NgayDangKy = dangKyThiDau.NgayDangKy,
                TenThiDau = dangKyThiDau.TenThiDau,
                Avatar = dangKyThiDau.Avatar,
                Gmail = dangKyThiDau.Gmail,
                FBAccountID = dangKyThiDau.FBAccountID,
                SDT = dangKyThiDau.SDT,
                SinhNam = dangKyThiDau.SinhNam,
                NangLucLapTrinh = dangKyThiDau.NangLucLapTrinh,
                NgonNguLapTrinh = dangKyThiDau.NgonNguLapTrinh,
                HocTruongHoc = dangKyThiDau.HocTruongHoc,
                NgheNghiep = dangKyThiDau.NgheNghiep,
                MongMuon = dangKyThiDau.MongMuon,
            };
        }

        public DangKyThiDau ToEntity()
        {
            return new DangKyThiDau
            {
                Id = this.Id,
                NgayDangKy = this.NgayDangKy,
                TenThiDau = this.TenThiDau,
                Avatar = this.Avatar,
                Gmail = this.Gmail,
                FBAccountID = this.FBAccountID,
                SDT = this.SDT,
                SinhNam = this.SinhNam,
                NangLucLapTrinh = this.NangLucLapTrinh,
                NgonNguLapTrinh = this.NgonNguLapTrinh,
                HocTruongHoc = this.HocTruongHoc,
                NgheNghiep = this.NgheNghiep,
                MongMuon = this.MongMuon,
            };
        }
    }
}
