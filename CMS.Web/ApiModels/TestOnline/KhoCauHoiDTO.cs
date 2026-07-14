using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class KhoCauHoiDTO
    {
        public int Id { get; set; }
        public string TenKhoCauHoi { get; set; }
        public string KyHieuKho { get; set; }
        //public IEnumerable<CauHoiDTO> CauHoi { get; set; }
        public static KhoCauHoiDTO FromEntity(KhoCauHoi item)
        {
            return new KhoCauHoiDTO()
            {
                Id = item.Id,
                TenKhoCauHoi = item.TenKhoCauHoi,
                KyHieuKho = item.KyHieuKho,
            };
        }
        public KhoCauHoi ToEntity()
        {
            return new KhoCauHoi()
            {
                Id = this.Id,
                TenKhoCauHoi = this.TenKhoCauHoi,
                KyHieuKho = this.KyHieuKho,
            };
        }
    }
}