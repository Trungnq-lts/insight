using CMS.Core.Entities.TaskManagement;
using System;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class ChiTietCongViecDTO
    {
        public int Id { get; set; }
        public int? CongViecId { get; set; }
        public int? TrangThaiId { get; set; }
        public string TenChiTietCongViec { get; set; }
        public DateTime NgayHetHan { get; set; }
        public static ChiTietCongViecDTO FromEntity(ChiTietCongViec item)
        {
            return new ChiTietCongViecDTO()
            {
                Id = item.Id,
                CongViecId = item.CongViecId,
                TrangThaiId = item.TrangThaiId,
                TenChiTietCongViec = item.TenChiTietCongViec,
                NgayHetHan = item.NgayHetHan,
            };
        }
        public ChiTietCongViec ToEntity()
        {
            return new ChiTietCongViec()
            {
                Id = this.Id,
                CongViecId = this.CongViecId,
                TrangThaiId = this.TrangThaiId,
                TenChiTietCongViec = this.TenChiTietCongViec,
                NgayHetHan = this.NgayHetHan,
            };
        }
    }
}
