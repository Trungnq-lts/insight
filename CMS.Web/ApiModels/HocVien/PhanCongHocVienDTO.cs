using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels.HocVien
{
    public class PhanCongHocVienDTO
    {
        public int HocVienId { get; set; }
        public string TrungTam { get; set; }
        public string Sales { get; set; }
        public int? DangHocId { get; set; }
        public string AnhDaiDien { get; set; }
        public IEnumerable<ThongTin> ThongTin { get; set; }
        public IEnumerable<DangKyHoc> DangKyHoc { get; set; }
        public static PhanCongHocVienDTO FromEntity(CMS.Core.Entities.HocVien hv)
        {
            return new PhanCongHocVienDTO()
            {
                HocVienId = hv.Id,
                AnhDaiDien = hv.LinkAnhCaNhan,
                DangKyHoc = hv.DangKyHoc,
                ThongTin = hv.ThongTin
            };
        }
    }
}
