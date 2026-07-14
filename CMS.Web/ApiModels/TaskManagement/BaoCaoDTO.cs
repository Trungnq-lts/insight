using CMS.Core.Entities.TaskManagement;
using System;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class BaoCaoDTO
    {
        public int Id { get; set; }
        public int? ChiTietCongViecId { get; set; }
        public int? ThanhVienDuAnId { get; set; }
        public string NoiDung { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public ChiTietCongViecDTO ChiTietCongViec { get; set; }
        public ThanhVienDuAnDTO ThanhVienDuAn { get; set; }
        public static BaoCaoDTO FromEntity(BaoCao item)
        {
            return new BaoCaoDTO()
            {
                Id = item.Id,
                ChiTietCongViecId = item.ChiTietCongViecId,
                ThanhVienDuAnId = item.ThanhVienDuAnId,
                NoiDung = item.NoiDung,
                ThoiGianTao = item.ThoiGianTao,
                ThanhVienDuAn = item.ThanhVienDuAn != null ? ThanhVienDuAnDTO.FromEntity(item.ThanhVienDuAn) : null,
            };
        }
        public BaoCao ToEntity()
        {
            return new BaoCao()
            {
                Id = this.Id,
                ChiTietCongViecId = this.ChiTietCongViecId,
                ThanhVienDuAnId = this.ThanhVienDuAnId,
                NoiDung = this.NoiDung,
                ThoiGianTao = this.ThoiGianTao,
            };
        }
    }
}
