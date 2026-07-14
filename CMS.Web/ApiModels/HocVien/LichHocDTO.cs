using CMS.Core.Entities;
using CMS.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class LichHocDTO
    {
        public int Id { get; set; }
        public int HocVienId { get; set; }
        public int Thu { get; set; }
        public int Ca { get; set; }
        public DateTime ThoiGianDangKy { get; set; }
        public bool IsActive { get; set; }
        public HocVienDTO HocVien { get; set; }
        public IEnumerable<DiemDanhHocVienDTO> DiemDanhHocVien { get; set; }
        public static LichHocDTO FromEntity(LichHoc item)
        {
            if (item == null)
                return null;
            return new LichHocDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                Thu = item.Thu,
                Ca = (int)item.Ca,
                IsActive = item.IsActive,
                ThoiGianDangKy = item.ThoiGianDangKy,
                DiemDanhHocVien = item.DiemDanhHocVien?.Select(DiemDanhHocVienDTO.FromEntity),
                //HocVien = item.HocVien != null? HocVienDTO.FromEntity(item.HocVien) : null,
            };
        }
        public LichHoc ToEntity()
        {
            return new LichHoc()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                Thu = this.Thu,
                Ca = (CaHoc)this.Ca,
                IsActive = this.IsActive,
                HocVien = this.HocVien?.ToEntity(),
            };
        }
    }
}