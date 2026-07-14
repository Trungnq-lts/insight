using CMS.Core.Entities;
using System;

namespace CMS.Web.ApiModels
{
    public class TrangThaiHocVienDTO
    {
        public int Id { get; set; }
        public int HocVienId { get; set; }
        public int TrangThaiId { get; set; }
        public DateTime NgayTao { get; set; }
        public string GhiChu { get; set; }
        //public HocVienDTO HocVien { get; set; }
        public TrangThaiDTO TrangThai { get; set; }

        public static TrangThaiHocVienDTO FromEntity(TrangThaiHocVien item)
        {
            return new TrangThaiHocVienDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                TrangThaiId = item.TrangThaiId,
                NgayTao = item.NgayTao,
                GhiChu = item.GhiChu,
                // HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
                TrangThai = item.TrangThai != null ? TrangThaiDTO.FromEntity(item.TrangThai) : null,
            };
        }
        public TrangThaiHocVien ToEntity()
        {
            return new TrangThaiHocVien()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                TrangThaiId = this.TrangThaiId,
                NgayTao = this.NgayTao,
                GhiChu = this.GhiChu,
                // HocVien = this.HocVien?.ToEntity(),
                //TrangThai = this.TrangThai?.ToEntity(),
            };
        }
    }
}
