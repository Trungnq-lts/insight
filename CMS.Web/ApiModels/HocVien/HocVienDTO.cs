using CMS.Core.DTOs;
using CMS.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class HocVienDTO
    {
        public int Id { get; set; }
        public int? NguoiDungId { get; set; }
        public int? TinhThanhId { get; set; }
        public int? QuanHuyenId { get; set; }
        public int? XaPhuongId { get; set; }
        public int? TruongDaiHocId { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string Sdt { get; set; }
        public string Cmtnd { get; set; }
        public string DiaChi { get; set; }
        public string LinkAnhCaNhan { get; set; }
        public string LinkAnhMatTruoc { get; set; }
        public string LinkAnhMatSau { get; set; }
        public string Account { get; set; }
        public bool? BietQuaFaceBook { get; set; }
        public bool? BietQuaWeb { get; set; }
        public bool? BietQuaGioiThieu { get; set; }
        public string TenNguoiGioiThieu { get; set; }
        public string Email { get; set; }
        public string LinkFaceBook { get; set; }
        public string LinkSkype { get; set; }
        public string LinkZalo { get; set; }
        public bool? DaDienDu { get; set; }
        public bool? DaMarketing { get; set; }
        public string TenKhoa { get; set; }
        public int? NamThu { get; set; }
        public bool? Locked { get; set; }
        public ThongTinHocTapDTO ThongTinHocTap { get; set; }
        public TinhThanhDTO TinhThanh { get; set; }
        public IEnumerable<DangKyHocDTO> DangKyHoc { get; set; }
        public IEnumerable<DiemDanhHocVienDTO> DiemDanhHocVien { get; set; }
        public TruongDaiHocDTO TruongDaiHoc { get; set; }
        public IEnumerable<LamBaiTapDTO> LamBaiTap { get; set; }
        public IEnumerable<LichHocDTO> LichHoc { get; set; }
        public IEnumerable<LyDoHocVienThamGiaDTO> LyDoHocVienThamGia { get; set; }
        public IEnumerable<TrangThaiHocVienDTO> TrangThaiHocVien { get; set; }
        public IEnumerable<TuongTacDTO> TuongTac { get; set; }
        public IEnumerable<ThongTinDTO> ThongTin { get; set; }
        public IEnumerable<ApplicationUserRole> Roles { get; set; }
        public static HocVienDTO FromEntity(CMS.Core.Entities.HocVien item)
        {
            return new HocVienDTO()
            {
                Id = item.Id,
                Account = item.Account,
                TruongDaiHocId = item.TruongDaiHocId,
                TinhThanhId = item.TinhThanhId,
                QuanHuyenId = item.QuanHuyenId,
                XaPhuongId = item.XaPhuongId,
                HoTen = item.HoTen,
                NgaySinh = item.NgaySinh,
                Sdt = item.Sdt,
                Cmtnd = item.Cmtnd,
                DiaChi = item.DiaChi,
                LinkAnhCaNhan = item.LinkAnhCaNhan,
                LinkAnhMatTruoc = item.LinkAnhMatTruoc,
                LinkAnhMatSau = item.LinkAnhMatSau,
                BietQuaFaceBook = item.BietQuaFaceBook,
                BietQuaWeb = item.BietQuaWeb,
                BietQuaGioiThieu = item.BietQuaGioiThieu,
                TenNguoiGioiThieu = item.TenNguoiGioiThieu,
                Email = item.Email,
                LinkFaceBook = item.LinkFaceBook,
                LinkSkype = item.LinkSkype,
                LinkZalo = item.LinkZalo,
                DaDienDu = item.DaDienDu,
                DaMarketing = item.DaMarketing,
                TenKhoa = item.TenKhoa,
                NamThu = item.NamThu,
                Locked = item.Locked,
                DangKyHoc = item.DangKyHoc?.Select(DangKyHocDTO.FromEntity),
                TruongDaiHoc = item.TruongDaiHoc != null ? TruongDaiHocDTO.FromEntity(item.TruongDaiHoc) : null,
                TinhThanh = item.TinhThanh != null ? TinhThanhDTO.FromEntity(item.TinhThanh) : null,
                LamBaiTap = item.LamBaiTap?.Select(LamBaiTapDTO.FromEntity),
                LichHoc = item.LichHoc?.Select(LichHocDTO.FromEntity),
                LyDoHocVienThamGia = item.LyDoHocVienThamGia?.Select(LyDoHocVienThamGiaDTO.FromEntity),
                TrangThaiHocVien = item.TrangThaiHocVien?.Select(TrangThaiHocVienDTO.FromEntity),
            };
        }
        public CMS.Core.Entities.HocVien ToEntity()
        {
            return new CMS.Core.Entities.HocVien()
            {
                Id = this.Id,
                Account = this.Account,
                TruongDaiHocId = this.TruongDaiHocId,
                TinhThanhId = this.TinhThanhId,
                QuanHuyenId = this.QuanHuyenId,
                XaPhuongId = this.XaPhuongId,
                HoTen = this.HoTen,
                NgaySinh = this.NgaySinh,
                Sdt = this.Sdt,
                Cmtnd = this.Cmtnd,
                DiaChi = this.DiaChi,
                LinkAnhCaNhan = this.LinkAnhCaNhan,
                LinkAnhMatTruoc = this.LinkAnhMatTruoc,
                LinkAnhMatSau = this.LinkAnhMatSau,
                BietQuaFaceBook = this.BietQuaFaceBook ?? false,
                BietQuaWeb = this.BietQuaWeb ?? false,
                BietQuaGioiThieu = this.BietQuaGioiThieu ?? false,
                TenNguoiGioiThieu = this.TenNguoiGioiThieu,
                Email = this.Email,
                LinkFaceBook = this.LinkFaceBook,
                LinkSkype = this.LinkSkype,
                LinkZalo = this.LinkZalo,
                DaDienDu = this.DaDienDu ?? false,
                DaMarketing = this.DaMarketing,
                TenKhoa = this.TenKhoa,
                NamThu = this.NamThu,
                Locked = this.Locked ?? false,
                DangKyHoc = this.DangKyHoc?.Select(x => x.ToEntity()).ToList(),
                TruongDaiHoc = this.TruongDaiHoc?.ToEntity(),
                LamBaiTap = this.LamBaiTap?.Select(x => x.ToEntity()).ToList(),
                LichHoc = this.LichHoc?.Select(x => x.ToEntity()).ToList(),
                LyDoHocVienThamGia = this.LyDoHocVienThamGia?.Select(x => x.ToEntity()).ToList(),
                TrangThaiHocVien = this.TrangThaiHocVien?.Select(x => x.ToEntity()).ToList(),
            };
        }
        public static HocVienDTO ToEntityParam(HocVienDTO item)
        {
            return new HocVienDTO()
            {
                Id = item.Id,
                Account = item.Account,
                HoTen = item.HoTen,
            };
        }
    }
}