using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class DotTuyenSinhDTO
    {
        public int Id { get; set; }
        public string TenDotTuyenSinh { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<DangKyHocDTO> DangKyHoc { get; set; }
        public static DotTuyenSinhDTO FromEntity(DotTuyenSinh item)
        {
            return new DotTuyenSinhDTO()
            {
                Id = item.Id,
                TenDotTuyenSinh = item.TenDotTuyenSinh,
                TuNgay = item.TuNgay,
                DenNgay = item.DenNgay,
                IsActive = item.IsActive,
                DangKyHoc = item.DangKyHoc?.Select(DangKyHocDTO.FromEntity),
            };
        }
        public DotTuyenSinh ToEntity()
        {
            return new DotTuyenSinh()
            {
                Id = this.Id,
                TenDotTuyenSinh = this.TenDotTuyenSinh,
                TuNgay = this.TuNgay,
                DenNgay = this.DenNgay,
                IsActive = this.IsActive,
                DangKyHoc = this.DangKyHoc?.Select(x => x.ToEntity()),
            };
        }
    }
}