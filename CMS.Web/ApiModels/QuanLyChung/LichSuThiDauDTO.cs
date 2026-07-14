using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class LichSuThiDauDTO
    {
        public int Id { get; set; }
        public int DoiThuID { get; set; }
        public int GiaiDauID { get; set; }
        public int EloThuong { get; set; }
        public int EloGiaiDau { get; set; }

        public static LichSuThiDauDTO FromEntity(LichSuThiDau lichSuThiDau)
        {
            return new LichSuThiDauDTO
            {
                Id = lichSuThiDau.Id,
                DoiThuID = lichSuThiDau.DoiThuID,
                GiaiDauID = lichSuThiDau.GiaiDauID,
                EloThuong = lichSuThiDau.EloThuong,
                EloGiaiDau = lichSuThiDau.EloGiaiDau,
            };
        }

        public LichSuThiDau ToEntity()
        {
            return new LichSuThiDau
            {
                Id = this.Id,
                DoiThuID = this.DoiThuID,
                GiaiDauID = this.GiaiDauID,
                EloThuong = this.EloThuong,
                EloGiaiDau = this.EloGiaiDau,
            };
        }
    }
}
