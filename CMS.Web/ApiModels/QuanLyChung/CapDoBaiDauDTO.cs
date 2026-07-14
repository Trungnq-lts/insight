using CMS.Core.Entities.ThiDau;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class CapDoBaiDauDTO
    {
        public int Id { get; set; }
        public string TenDoKho { get; set; }
        public int TileNhan { get; set; }

        public static CapDoBaiDauDTO FromEntity(CapDoBaiDau capDoBaiDau)
        {
            return new CapDoBaiDauDTO
            {
                Id = capDoBaiDau.Id,
                TenDoKho = capDoBaiDau.TenDoKho,
                TileNhan = capDoBaiDau.TileNhan,
            };
        }

        public CapDoBaiDau ToEntity()
        {
            return new CapDoBaiDau
            {
                Id = this.Id,
                TenDoKho = this.TenDoKho,
                TileNhan = this.TileNhan,
            };
        }
    }
}
