using CMS.Core.Entities;
using System;

namespace CMS.Web.ApiModels
{
    public class TuongTacDTO
    {
        public int Id { get; set; }
        public int? ThongTinId { get; set; }
        public int? NhanVienId { get; set; }
        public int? HocVienId { get; set; }
        public string NoiDungBinhLuan { get; set; }
        public bool isDelete { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public DateTime ThoiGianCapNhat { get; set; }
        public ThongTinDTO ThongTin { get; set; }
        public HocVienDTO HocVien { get; set; }

        public static TuongTacDTO FromEntity(TuongTac item)
        {
            return new TuongTacDTO()
            {
                Id = item.Id,
                ThongTinId = item.ThongTinId,
                HocVienId = item.HocVienId,
                NoiDungBinhLuan = item.NoiDungBinhLuan,
                isDelete = item.isDelete,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
            };
        }
        public TuongTac ToEntity()
        {
            return new TuongTac()
            {
                Id = this.Id,
                ThongTinId = this.ThongTinId,
                HocVienId = this.HocVienId,
                NoiDungBinhLuan = this.NoiDungBinhLuan,
                isDelete = this.isDelete,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
            };
        }
    }

}
