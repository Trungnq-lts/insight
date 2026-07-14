using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class NgonNguDauDTO
    {
        public int Id { get; set; }
        public int GiaiDauID { get; set; }
        public int NgonNguLapTrinhID { get; set; }

        public static NgonNguDauDTO FromEntity(NgonNguDau ngonNguDau)
        {
            return new NgonNguDauDTO
            {
                Id = ngonNguDau.Id,
                GiaiDauID = ngonNguDau.GiaiDauID,
                NgonNguLapTrinhID = ngonNguDau.NgonNguLapTrinhID,
            };
        }

        public NgonNguDau ToEntity()
        {
            return new NgonNguDau
            {
                Id = this.Id,
                GiaiDauID = this.GiaiDauID,
                NgonNguLapTrinhID = this.NgonNguLapTrinhID,
            };
        }
    }
}
