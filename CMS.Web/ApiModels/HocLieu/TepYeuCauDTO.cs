using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class TepYeuCauDTO
    {
        public int Id { get; set; }
        public int BaiTapId { get; set; }
        public string TenTep { get; set; }
        public string NgonNgu { get; set; }
        public string GoiYLam { get; set; }

        public string YeuCau { get; set; }
        public string BaiGiaiMau { get; set; }
        public IEnumerable<ChiTietTepLamDTO> ChiTietTepLam { get; set; }
        public BaiTapDTO BaiTap { get; set; }
        public static TepYeuCauDTO FromEntity(TepYeuCau item, bool includeBaiGiaiMau = true)
        {
            return new TepYeuCauDTO()
            {
                Id = item.Id,
                BaiTapId = item.BaiTapId,
                TenTep = item.TenTep,
                GoiYLam = item.GoiYLam,
                YeuCau = item.YeuCau,
                BaiGiaiMau = includeBaiGiaiMau ? item.BaiGiaiMau : null,
                ChiTietTepLam = item.ChiTietTepLam?.Select(ChiTietTepLamDTO.FromEntity),
                NgonNgu = item.NgonNgu,
                //BaiTap = item.BaiTap != null? BaiTapDTO.FromEntity(item.BaiTap) : null,
            };
        }
        public TepYeuCau ToEntity()
        {
            return new TepYeuCau()
            {
                Id = this.Id,
                BaiTapId = this.BaiTapId,
                TenTep = this.TenTep,
                GoiYLam = this.GoiYLam,
                YeuCau = this.YeuCau,
                BaiGiaiMau = this.BaiGiaiMau,
                NgonNgu = this.NgonNgu,
                ChiTietTepLam = this.ChiTietTepLam?.Select(x => x.ToEntity()),
                //BaiTap = this.BaiTap?.ToEntity(),
            };
        }
    }
}