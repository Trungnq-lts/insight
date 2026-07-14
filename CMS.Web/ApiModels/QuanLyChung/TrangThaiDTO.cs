using CMS.Core.Entities;

namespace CMS.Web.ApiModels
{
    public class TrangThaiDTO
    {
        public int Id { get; set; }
        public string TenTrangThai { get; set; }
        //public IEnumerable<TrangThaiHocVienDTO> TrangThaiHocVien { get; set; }
        public static TrangThaiDTO FromEntity(TrangThai item)
        {
            return new TrangThaiDTO()
            {
                Id = item.Id,
                TenTrangThai = item.TenTrangThai,
                //TrangThaiHocVien = item.TrangThaiHocVien?.Select(TrangThaiHocVienDTO.FromEntity),
            };
        }
        public TrangThai ToEntity()
        {
            return new TrangThai()
            {
                Id = this.Id,
                TenTrangThai = this.TenTrangThai,
                //TrangThaiHocVien = this.TrangThaiHocVien?.Select(x => x.ToEntity()),
            };
        }
    }
}

