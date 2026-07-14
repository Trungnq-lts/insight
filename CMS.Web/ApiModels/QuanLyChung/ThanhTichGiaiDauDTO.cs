using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class ThanhTichGiaiDauDTO
    {
        public int Id { get; set; }
        public int ThanhTichID { get; set; }
        public int GiaiDauID { get; set; }

        public static ThanhTichGiaiDauDTO FromEntity(ThanhTichGiaiDau thanhTichGiaiDau)
        {
            return new ThanhTichGiaiDauDTO
            {
                Id = thanhTichGiaiDau.Id,
                ThanhTichID = thanhTichGiaiDau.ThanhTichID,
                GiaiDauID = thanhTichGiaiDau.GiaiDauID,
            };
        }

        public ThanhTichGiaiDau ToEntity()
        {
            return new ThanhTichGiaiDau
            {
                Id = this.Id,
                ThanhTichID = this.ThanhTichID,
                GiaiDauID = this.GiaiDauID,
            };
        }
    }
}
