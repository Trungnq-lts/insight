using CMS.Core.Entities.TaskManagement;
using System;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class TrangThaiDuAnDTO
    {
        public int Id { get; set; }
        public int? DuAnId { get; set; }
        public int? TrangThaiId { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public TrangThaiDTO TrangThai { get; set; }
        public int? SoLuongCongViec { get; set; }
        public static TrangThaiDuAnDTO FromEntity(TrangThaiDuAn item)
        {
            return new TrangThaiDuAnDTO()
            {
                Id = item.Id,
                DuAnId = item.DuAnId,
                TrangThaiId = item.TrangThaiId,
                ThoiGianTao = item.ThoiGianTao,
                TrangThai = item.TrangThai != null ? TrangThaiDTO.FromEntity(item.TrangThai) : null,

            };
        }
        public TrangThaiDuAn ToEntity()
        {
            return new TrangThaiDuAn()
            {
                Id = this.Id,
                DuAnId = this.DuAnId,
                TrangThaiId = this.TrangThaiId,
                ThoiGianTao = this.ThoiGianTao
            };
        }
    }
}
