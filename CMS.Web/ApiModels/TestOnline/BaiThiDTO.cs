using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class BaiThiDTO
    {
        public int Id { get; set; }
        public int DeThiId { get; set; }
        public string TaiKhoan { get; set; }
        public int HocVienId { get; set; }
        public string HoTen { get; set; }
        public string LinkAnhCaNhan { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public DateTime? ThoiGianHoanThanh { get; set; }
        public DateTime? NgayCham { get; set; }
        public double? TongDiemCham { get; set; }
        public double? TongDiemToiDa { get; set; }
        public int ThoiGianLamBai { get; set; }
        public int ThuHang { get; set; }
        public bool DaNopBai { get; set; }
        public bool DaChamDiem { get; set; }
        public bool DaBaoKetQua { get; set; }
        public DeThiDTO DeThi { get; set; }
        public HocVienDTO HocVien { get; set; }
        public IEnumerable<ChiTietBaiThiDTO> ChiTietBaiThi { get; set; }
        public static BaiThiDTO FromEntity(BaiThi item)
        {
            if (item == null)
                return null;
            return new BaiThiDTO()
            {
                Id = item.Id,
                DeThiId = item.DeThiId,
                TaiKhoan = item.TaiKhoan,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianHoanThanh = item.ThoiGianHoanThanh,
                NgayCham = item.NgayCham,
                TongDiemCham = item.TongDiemCham,
                TongDiemToiDa = item.TongDiemToiDa,
                DaNopBai = item.DaNopBai,
                DaChamDiem = item.DaChamDiem,
                DaBaoKetQua = item.DaBaoKetQua,
                HocVienId = item.HocVien != null ? item.HocVien.Id : 0,
                HoTen = item.HocVien != null ? item.HocVien.HoTen : null,
                LinkAnhCaNhan = item.HocVien != null ? item.HocVien.LinkAnhCaNhan : null,
                //DeThi = item.DeThi != null ? DeThiDTO.FromEntity(item.DeThi) : null,
                //HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
                ChiTietBaiThi = item.ChiTietBaiThi?.Select(ChiTietBaiThiDTO.FromEntity),
            };
        }
        public BaiThi ToEntity()
        {
            return new BaiThi()
            {
                Id = this.Id,
                DeThiId = this.DeThiId,
                TaiKhoan = this.TaiKhoan,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianHoanThanh = this.ThoiGianHoanThanh,
                NgayCham = this.NgayCham,
                TongDiemCham = this.TongDiemCham,
                TongDiemToiDa = this.TongDiemToiDa,
                DaNopBai = this.DaNopBai,
                DaChamDiem = this.DaChamDiem,
                DaBaoKetQua = this.DaBaoKetQua,
                DeThi = this.DeThi?.ToEntity(),
                ChiTietBaiThi = this.ChiTietBaiThi?.Select(x => x.ToEntity()),
            };
        }
    }
}