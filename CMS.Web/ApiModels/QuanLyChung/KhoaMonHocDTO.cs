using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class KhoaMonHocDTO
    {
        public int Id { get; set; }
        public int KhoaHocId { get; set; }
        public int MonHocId { get; set; }
        public int SoThuTu { get; set; }
        public KhoaHocDTO KhoaHoc { get; set; }
        public MonHocDTO MonHoc { get; set; }
        public static KhoaMonHocDTO FromEntity(KhoaMonHoc item)
        {
            return new KhoaMonHocDTO()
            {
                Id = item.Id,
                KhoaHocId = item.KhoaHocId,
                MonHocId = item.MonHocId,
                SoThuTu = item.SoThuTu,
                KhoaHoc = item.KhoaHoc != null ? KhoaHocDTO.FromEntity(item.KhoaHoc) : null,
                MonHoc = item.MonHoc != null ? MonHocDTO.FromEntity(item.MonHoc) : null,
            };
        }
        public KhoaMonHoc ToEntity()
        {
            return new KhoaMonHoc()
            {
                Id = this.Id,
                KhoaHocId = this.KhoaHocId,
                MonHocId = this.MonHocId,
                SoThuTu = this.SoThuTu,
                KhoaHoc = this.KhoaHoc?.ToEntity(),
                MonHoc = this.MonHoc?.ToEntity(),
            };
        }
    }
}