using CMS.Core.Entities.TaskManagement;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class LoaiCongViecDTO
    {
        public int Id { get; set; }
        public string TenLoaiCongViec { get; set; }
        public static LoaiCongViecDTO FromEntity(LoaiCongViec item)
        {
            return new LoaiCongViecDTO()
            {
                Id = item.Id,
                TenLoaiCongViec = item.TenLoaiCongViec,
            };
        }
        public LoaiCongViec ToEntity()
        {
            return new LoaiCongViec()
            {
                Id = this.Id,
                TenLoaiCongViec = this.TenLoaiCongViec,
            };
        }
    }
}
