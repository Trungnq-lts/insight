using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class GoiKhoaHocDTO
    {
        public int Id { get; set; }
        public int? KhoaHocId { get; set; }
        public int? GoiChuongTrinhId { get; set; }
        public string MoTa { get; set; }
        public int GiaThanh { get; set; }
        public int ThuTu { get; set; }
        public KhoaHocDTO KhoaHoc { get; set; }
        public GoiChuongTrinhDTO GoiChuongTrinh { get; set; }
        public static GoiKhoaHocDTO FromEntity(GoiKhoaHoc item)
        {
            return new GoiKhoaHocDTO()
            {
                Id = item.Id,
                KhoaHocId = item.KhoaHocId,
                GoiChuongTrinhId = item.GoiChuongTrinhId,
                MoTa = item.MoTa,
                GiaThanh = item.GiaThanh,
                ThuTu = item.ThuTu,
                KhoaHoc = item.KhoaHoc != null ? KhoaHocDTO.FromEntity(item.KhoaHoc) : null,
                GoiChuongTrinh = item.GoiChuongTrinh != null ? GoiChuongTrinhDTO.FromEntity(item.GoiChuongTrinh) : null,
            };
        }
        public GoiKhoaHoc ToEntity()
        {
            return new GoiKhoaHoc()
            {
                Id = this.Id,
                KhoaHocId = this.KhoaHocId,
                GoiChuongTrinhId = this.GoiChuongTrinhId,
                MoTa = this.MoTa,
                GiaThanh = this.GiaThanh,
                ThuTu = this.ThuTu,
                //KhoaHoc = this.KhoaHoc?.ToEntity(),
                //GoiChuongTrinh = this.GoiChuongTrinh?.ToEntity(),
            };
        }
    }
}