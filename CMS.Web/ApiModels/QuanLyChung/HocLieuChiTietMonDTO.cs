using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class HocLieuChiTietMonDTO
    {
        public int Id { get; set; }
        public int LoaiHocLieuId { get; set; }
        public int ChiTietMonHocId { get; set; }
        public string LinkFile { get; set; }
        public LoaiHocLieuDTO LoaiHocLieu { get; set; }
        public ChiTietMonHocDTO ChiTietMonHoc { get; set; }
        public static HocLieuChiTietMonDTO FromEntity(HocLieuChiTietMon item)
        {
            return new HocLieuChiTietMonDTO()
            {
                Id = item.Id,
                LoaiHocLieuId = item.LoaiHocLieuId,
                ChiTietMonHocId = item.ChiTietMonHocId,
                LinkFile = item.LinkFile,
                LoaiHocLieu = item.LoaiHocLieu != null ? LoaiHocLieuDTO.FromEntity(item.LoaiHocLieu) : null,
                //ChiTietMonHoc = item.ChiTietMonHoc != null ? ChiTietMonHocDTO.FromEntity(item.ChiTietMonHoc) : null,
            };
        }
        public HocLieuChiTietMon ToEntity()
        {
            return new HocLieuChiTietMon()
            {
                Id = this.Id,
                LoaiHocLieuId = this.LoaiHocLieuId,
                ChiTietMonHocId = this.ChiTietMonHocId,
                LinkFile = this.LinkFile,
                LoaiHocLieu = this.LoaiHocLieu?.ToEntity(),
                ChiTietMonHoc = this.ChiTietMonHoc?.ToEntity(),
            };
        }
    }
}