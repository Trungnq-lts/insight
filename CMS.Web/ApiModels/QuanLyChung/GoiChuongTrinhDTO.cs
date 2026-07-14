using CMS.Core.Entities;
using System.Collections.Generic;
namespace CMS.Web.ApiModels
{
    public class GoiChuongTrinhDTO
    {
        public int Id { get; set; }
        public string TenGoiChuongTrinh { get; set; }
        public IEnumerable<GoiKhoaHocDTO> GoiKhoaHoc { get; set; }
        public static GoiChuongTrinhDTO FromEntity(GoiChuongTrinh item)
        {
            return new GoiChuongTrinhDTO()
            {
                Id = item.Id,
                TenGoiChuongTrinh = item.TenGoiChuongTrinh,
                //GoiKhoaHoc = item.GoiKhoaHoc?.Select(GoiKhoaHocDTO.FromEntity),
            };
        }
        public GoiChuongTrinh ToEntity()
        {
            return new GoiChuongTrinh()
            {
                Id = this.Id,
                TenGoiChuongTrinh = this.TenGoiChuongTrinh,
                //GoiKhoaHoc = this.GoiKhoaHoc?.Select(x => x.ToEntity()),
            };
        }
    }
}