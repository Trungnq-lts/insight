using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class LuatTinhDiemDTO
    {
        public int Id { get; set; }
        public string TenLuat { get; set; }
        public string MoTa { get; set; }

        public static LuatTinhDiemDTO FromEntity(LuatTinhDiem luatTinhDiem)
        {
            return new LuatTinhDiemDTO
            {
                Id = luatTinhDiem.Id,
                TenLuat = luatTinhDiem.TenLuat,
                MoTa = luatTinhDiem.MoTa,
            };
        }

        public LuatTinhDiem ToEntity()
        {
            return new LuatTinhDiem
            {
                Id = this.Id,
                TenLuat = this.TenLuat,
                MoTa = this.MoTa,
            };
        }
    }
}
