using CMS.Core.Entities.TaskManagement;
using System;
namespace CMS.Web.ApiModels.TaskManagement
{
    public class ThanhVienDuAnDTO
    {
        public int Id { get; set; }
        public int? QuyenDuAnId { get; set; }
        public int? HocVienId { get; set; }
        public DateTime? NgayThamGia { get; set; }
        public string GhiChu { get; set; }
        public QuyenDuAnDTO QuyenDuAn { get; set; }
        public HocVienDTO HocVien { get; set; }
        public static ThanhVienDuAnDTO FromEntity(ThanhVienDuAn item)
        {
            return new ThanhVienDuAnDTO()
            {
                Id = item.Id,
                QuyenDuAnId = item.QuyenDuAnId,
                HocVienId = item.HocVienId,
                NgayThamGia = item.NgayThamGia,
                QuyenDuAn = item.QuyenDuAn != null ? QuyenDuAnDTO.FromEntity(item.QuyenDuAn) : null,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
            };
        }
        public ThanhVienDuAn ToEntity()
        {
            return new ThanhVienDuAn()
            {
                Id = this.Id,
                QuyenDuAnId = this.QuyenDuAnId,
                HocVienId = this.HocVienId,
                NgayThamGia = this.NgayThamGia,
                GhiChu = this.GhiChu
            };
        }
    }
}
