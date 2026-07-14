using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class TheThucThiDauDTO
    {
        public int Id { get; set; }
        public string TenTheThuc { get; set; }
        public string MoTa { get; set; }

        public static TheThucThiDauDTO FromEntity(TheThucThiDau theThucThiDau)
        {
            return new TheThucThiDauDTO
            {
                Id = theThucThiDau.Id,
                TenTheThuc = theThucThiDau.TenTheThuc,
                MoTa = theThucThiDau.MoTa,
            };
        }

        public TheThucThiDau ToEntity()
        {
            return new TheThucThiDau
            {
                Id = this.Id,
                TenTheThuc = this.TenTheThuc,
                MoTa = this.MoTa,
            };
        }
    }
}
