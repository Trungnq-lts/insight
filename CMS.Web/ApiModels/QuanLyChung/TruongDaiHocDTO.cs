using CMS.Core.Entities;
using System.Collections.Generic;
namespace CMS.Web.ApiModels
{
    public class TruongDaiHocDTO
    {
        public int Id { get; set; }
        public string TenTruongDaiHoc { get; set; }
        public IEnumerable<HocVienDTO> HocVien { get; set; }
        public static TruongDaiHocDTO FromEntity(TruongDaiHoc item)
        {
            return new TruongDaiHocDTO()
            {
                Id = item.Id,
                TenTruongDaiHoc = item.TenTruongDaiHoc,
            };
        }
        public TruongDaiHoc ToEntity()
        {
            return new TruongDaiHoc()
            {
                Id = this.Id,
                TenTruongDaiHoc = this.TenTruongDaiHoc,
            };
        }
    }
}