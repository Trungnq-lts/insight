using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class PhanCongTroGiangDTO
    {
        public int Id { get; set; }
        public int HocVienId { get; set; }
        public int TroGiangId { get; set; }
        public HocVienDTO HocVien { get; set; }
        public HocVienDTO TroGiang { get; set; }
        public static PhanCongTroGiangDTO FromEntity(PhanCongTroGiang item)
        {
            if (item == null) return null;
            return new PhanCongTroGiangDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                TroGiangId = item.TroGiangId,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
                TroGiang = item.TroGiang != null ? HocVienDTO.FromEntity(item.TroGiang) : null,
            };
        }
        public PhanCongTroGiang ToEntity()
        {
            return new PhanCongTroGiang()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                TroGiangId = this.TroGiangId
            };
        }
    }
}