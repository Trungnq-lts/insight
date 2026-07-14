using CMS.Core.Entities;
using System.Collections.Generic;
namespace CMS.Web.ApiModels
{
    public class MucThongTinDTO
    {
        public int Id { get; set; }
        public string TenMuc { get; set; }
        public string Icon { get; set; }
        public bool IsPublicCreate { get; set; }
        public IEnumerable<ThongTinDTO> ThongTin { get; set; }
        public static MucThongTinDTO FromEntity(MucThongTin item)
        {
            return new MucThongTinDTO()
            {
                Id = item.Id,
                TenMuc = item.TenMuc,
                Icon = item.Icon,
                IsPublicCreate = item.IsPublicCreate,
                //ThongTin = item.ThongTin?.Select(ThongTinDTO.FromEntity),
            };
        }
        public MucThongTin ToEntity()
        {
            return new MucThongTin()
            {
                Id = this.Id,
                TenMuc = this.TenMuc,
                Icon = this.Icon,
                IsPublicCreate = this.IsPublicCreate,
                //ThongTin = this.ThongTin?.Select(x => x.ToEntity()),
            };
        }
    }
}