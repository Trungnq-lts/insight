using CMS.Core.Entities.TaskManagement;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class TrangThaiDTO
    {
        public int Id { get; set; }
        public string TenTrangThai { get; set; }
        public IEnumerable<CongViecDTO> CongViec { get; set; }
        public static TrangThaiDTO FromEntity(TrangThai item)
        {
            return new TrangThaiDTO()
            {
                Id = item.Id,
                TenTrangThai = item.TenTrangThai,
                CongViec = item.CongViec?.Select(x => CongViecDTO.FromEntity(x)),
            };
        }
        public TrangThai ToEntity()
        {
            return new TrangThai()
            {
                Id = this.Id,
                TenTrangThai = this.TenTrangThai
            };
        }
    }
}
