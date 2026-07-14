using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class LopHocDTO
    {
        public int Id { get; set; }
        public string TenLopHoc { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public int TroGiangId { get; set; }
        public bool IsActive { get; set; }
        public HocVienDTO TroGiang { get; set; }
        public IEnumerable<DangKyHocDTO> DangKyHoc { get; set; }
        public static LopHocDTO FromEntity(LopHoc item)
        {
            return new LopHocDTO()
            {
                Id = item.Id,
                TenLopHoc = item.TenLopHoc,
                //TenTroGiang = item.TroGiang?.HoTen,
                NgayBatDau = item.NgayBatDau,
                NgayKetThuc = item.NgayKetThuc,
                GioBatDau = item.GioBatDau,
                GioKetThuc = item.GioKetThuc,
                TroGiangId = item.TroGiangId,
                IsActive = item.IsActive,
                TroGiang = item.TroGiang != null ? HocVienDTO.FromEntity(item.TroGiang) : null,
                DangKyHoc = item.DangKyHoc?.Select(DangKyHocDTO.FromEntity),
            };
        }
        public LopHoc ToEntity()
        {
            return new LopHoc()
            {
                Id = this.Id,
                TenLopHoc = this.TenLopHoc,
                NgayBatDau = this.NgayBatDau,
                NgayKetThuc = this.NgayKetThuc,
                TroGiangId = this.TroGiangId,
                GioBatDau = this.GioBatDau,
                GioKetThuc = this.GioKetThuc,
                IsActive = this.IsActive,
                TroGiang = this.TroGiang?.ToEntity(),
                DangKyHoc = this.DangKyHoc?.Select(x => x.ToEntity()),
            };
        }
    }
}