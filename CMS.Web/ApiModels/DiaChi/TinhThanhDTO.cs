using CMS.Core.Entities;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class TinhThanhDTO
    {
        public int Id { get; set; }
        public string TenTinhThanh { get; set; }
        public IEnumerable<QuanHuyenDTO> QuanHuyen { get; set; }
        public static TinhThanhDTO FromEntity(TinhThanh item)
        {
            return new TinhThanhDTO()
            {
                Id = item.Id,
                TenTinhThanh = item.TenTinhThanh,
                QuanHuyen = item.QuanHuyen?.Select(QuanHuyenDTO.FromEntity),
            };
        }
        public TinhThanh ToEntity()
        {
            return new TinhThanh()
            {
                Id = this.Id,
                TenTinhThanh = this.TenTinhThanh,
                QuanHuyen = this.QuanHuyen?.Select(x => x.ToEntity()),
            };
        }
    }
}