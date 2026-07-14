using CMS.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class HocVienDiemDanhDTO
    {
        public int Id { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string Sdt { get; set; }
        public string LinkAnhCaNhan { get; set; }
        public string Account { get; set; }
        public string Email { get; set; }
        public ThongTinHocTapDTO ThongTinHocTap { get; set; }
        public IEnumerable<LamBaiTapDTO> LamBaiTap { get; set; }
        public IEnumerable<LichHocDTO> LichHoc { get; set; }
        public static HocVienDiemDanhDTO FromEntity(CMS.Core.Entities.HocVien item)
        {
            return new HocVienDiemDanhDTO()
            {
                Id = item.Id,
                HoTen = item.HoTen,
                NgaySinh = item.NgaySinh,
                Sdt = item.Sdt,
                LinkAnhCaNhan = item.LinkAnhCaNhan,
                Account = item.Account,
                Email = item.Email,
                LamBaiTap = item.LamBaiTap?.Select(LamBaiTapDTO.FromEntity),
                LichHoc = item.LichHoc?.Select(LichHocDTO.FromEntity),
            };
        }
    }
}