using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class NgonNguLapTrinhDTO
    {
        public int Id { get; set; }
        public string TenNgonNgu { get; set; }
        public string KeyMonaca { get; set; }
        public string MoTa { get; set; }

        public static NgonNguLapTrinhDTO FromEntity(NgonNguLapTrinh ngonNguLapTrinh)
        {
            return new NgonNguLapTrinhDTO
            {
                Id = ngonNguLapTrinh.Id,
                TenNgonNgu = ngonNguLapTrinh.TenNgonNgu,
                KeyMonaca = ngonNguLapTrinh.KeyMonaca,
                MoTa = ngonNguLapTrinh.MoTa,
            };
        }

        public NgonNguLapTrinh ToEntity()
        {
            return new NgonNguLapTrinh
            {
                Id = this.Id,
                TenNgonNgu = this.TenNgonNgu,
                KeyMonaca = this.KeyMonaca,
                MoTa = this.MoTa,
            };
        }
    }
}
