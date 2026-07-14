using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class ThongTinDTO
    {
        public int Id { get; set; }
        public int? TrungTamId { get; set; }
        public int? NhanVienId { get; set; }
        public int? HocVienId { get; set; }
        public int? MucThongTinId { get; set; }
        public string TieuDe { get; set; }
        public string MetaImage { get; set; }
        public string LinkYoutube { get; set; }
        public string NoiDung { get; set; }
        public string NguoiTao { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public DateTime ThoiGianCapNhat { get; set; }
        public bool TrangThai { get; set; }
        public bool LaNoiBat { get; set; }
        public bool LaThongBao { get; set; }
        public DateTime? NgayDang { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public int TotalBinhLuan { get; set; }
        public HocVienDTO HocVien { get; set; }
        public TrungTamDTO TrungTam { get; set; }
        public MucThongTinDTO MucThongTin { get; set; }
        public IEnumerable<TuongTacDTO> TuongTac { get; set; }
        public static ThongTinDTO FromEntity(ThongTin item)
        {
            if (item == null) return null;
            return new ThongTinDTO()
            {
                Id = item.Id,
                TrungTamId = item.TrungTamId,
                HocVienId = item.HocVienId,
                MucThongTinId = item.MucThongTinId,
                TieuDe = item.TieuDe,
                MetaImage = item.MetaImage,
                NoiDung = item.NoiDung,
                NguoiTao = item.NguoiTao,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                TrangThai = item.TrangThai,
                LaNoiBat = item.LaNoiBat,
                LaThongBao = item.LaThongBao,
                NgayDang = item.NgayDang,
                NgayHetHan = item.NgayHetHan,
                //TotalBinhLuan = 0,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
                TrungTam = item.TrungTam != null ? TrungTamDTO.FromEntity(item.TrungTam) : null,
                MucThongTin = item.MucThongTin != null ? MucThongTinDTO.FromEntity(item.MucThongTin) : null,
                TuongTac = item.TuongTac?.Select(TuongTacDTO.FromEntity),
                LinkYoutube = item.LinkYoutube
            };
        }
        public ThongTin ToEntity()
        {
            return new ThongTin()
            {
                Id = this.Id,
                TrungTamId = this.TrungTamId,
                HocVienId = this.HocVienId,
                MucThongTinId = this.MucThongTinId,
                TieuDe = this.TieuDe,
                NoiDung = this.NoiDung,
                MetaImage = this.MetaImage,
                TrangThai = this.TrangThai,
                LaNoiBat = this.LaNoiBat,
                LaThongBao = this.LaThongBao,
                NguoiTao = this.NguoiTao,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
                NgayDang = this.NgayDang,
                NgayHetHan = this.NgayHetHan,
                LinkYoutube=this.LinkYoutube,
            };
        }
    }
}