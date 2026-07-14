using CMS.Core.Entities.TaskManagement;
using System;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class PhanViecDTO
    {
        public int Id { get; set; }
        public int? CongViecId { get; set; }
        public int? ThanhVienDuAnId { get; set; }
        public ThanhVienDuAnDTO ThanhVienDuAn { get; set; }
        public DateTime NgayPhanViec { get; set; }
        public static PhanViecDTO FromEntity(PhanViec item)
        {
            return new PhanViecDTO()
            {
                Id = item.Id,
                CongViecId = item.CongViecId,
                ThanhVienDuAnId = item.ThanhVienDuAnId,
                NgayPhanViec = item.NgayPhanViec,
                ThanhVienDuAn = item.ThanhVienDuAn != null ? ThanhVienDuAnDTO.FromEntity(item.ThanhVienDuAn) : null,
            };
        }
        public PhanViec ToEntity()
        {
            return new PhanViec()
            {
                Id = this.Id,
                CongViecId = this.CongViecId,
                ThanhVienDuAnId = this.ThanhVienDuAnId,
                NgayPhanViec = this.NgayPhanViec
            };
        }
    }
}
