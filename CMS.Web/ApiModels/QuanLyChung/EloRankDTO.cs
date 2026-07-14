using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class EloRankDTO
    {
        public int Id { get; set; }
        public string TenCapDo { get; set; }
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }
        public int GiaTriTu { get; set; }
        public int GiaTriDen { get; set; }

        public static EloRankDTO FromEntity(EloRank eloRank)
        {
            return new EloRankDTO
            {
                Id = eloRank.Id,
                TenCapDo = eloRank.TenCapDo,
                HinhAnh = eloRank.HinhAnh,
                MoTa = eloRank.MoTa,
                GiaTriTu = eloRank.GiaTriTu,
                GiaTriDen = eloRank.GiaTriDen,
            };
        }

        public EloRank ToEntity()
        {
            return new EloRank
            {
                Id = this.Id,
                TenCapDo = this.TenCapDo,
                HinhAnh = this.HinhAnh,
                MoTa = this.MoTa,
                GiaTriTu = this.GiaTriTu,
                GiaTriDen = this.GiaTriDen,
            };
        }
    }
}
