using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class DangHocDTO
    {
        public int Id { get; set; }
        public int TienHocPhi { get; set; }
        public string TenDangHoc { get; set; }
        public IEnumerable<DangKyHocDTO> DangKyHoc { get; set; }
        public static DangHocDTO FromEntity(DangHoc item)
        {
            return new DangHocDTO()
            {
                Id = item.Id,
                TienHocPhi = item.TienHocPhi,
                TenDangHoc = item.TenDangHoc,
                // DangKyHoc = item.DangKyHoc?.Select(DangKyHocDTO.FromEntity),
            };
        }
        public DangHoc ToEntity()
        {
            return new DangHoc()
            {
                Id = this.Id,
                TienHocPhi = this.TienHocPhi,
                TenDangHoc = this.TenDangHoc,
                DangKyHoc = this.DangKyHoc?.Select(x => x.ToEntity()),
            };
        }
    }
}