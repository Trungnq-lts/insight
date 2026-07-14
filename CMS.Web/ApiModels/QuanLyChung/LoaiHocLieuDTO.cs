using CMS.Core.Entities;
using System.Collections.Generic;
namespace CMS.Web.ApiModels
{
    public class LoaiHocLieuDTO
    {
        public int Id { get; set; }
        public string TenLoai { get; set; }
        public string MoTa { get; set; }
        public IEnumerable<HocLieuChiTietMonDTO> HocLieuChiTietMon { get; set; }
        public static LoaiHocLieuDTO FromEntity(LoaiHocLieu item)
        {
            return new LoaiHocLieuDTO()
            {
                Id = item.Id,
                TenLoai = item.TenLoai,
                MoTa = item.MoTa,
                //HocLieuChiTietMon = item.HocLieuChiTietMon?.Select(HocLieuChiTietMonDTO.FromEntity),
            };
        }
        public LoaiHocLieu ToEntity()
        {
            return new LoaiHocLieu()
            {
                Id = this.Id,
                TenLoai = this.TenLoai,
                MoTa = this.MoTa,
                //HocLieuChiTietMon = this.HocLieuChiTietMon?.Select(x => x.ToEntity()),
            };
        }
    }
}