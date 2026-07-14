using CMS.Core.Entities;
using CMS.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class LamBaiTapDTO
    {
        public int Id { get; set; }
        public int HocVienId { get; set; }
        public int BaiTapId { get; set; }
        public int SoLanSai { get; set; }
        public TinhTrangLamBaiTap TinhTrang { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public IEnumerable<ChiTietTepLamDTO> ChiTietTepLam { get; set; }
        public HocVienDTO HocVien { get; set; }
        public BaiTapDTO BaiTap { get; set; }
        public static LamBaiTapDTO FromEntity(LamBaiTap item)
        {
            if (item == null)
                return null;
            return new LamBaiTapDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                BaiTapId = item.BaiTapId,
                SoLanSai = item.SoLanSai,
                TinhTrang = item.TinhTrang,
                NgayHoanThanh = item.NgayHoanThanh,
                ChiTietTepLam = item.ChiTietTepLam?.Select(x => ChiTietTepLamDTO.FromEntity(x)),
                //HocVien = item.HocVien != null? HocVienDTO.FromEntity(item.HocVien) : null,
                BaiTap = item.BaiTap != null ? BaiTapDTO.FromEntity(item.BaiTap) : null,
            };
        }
        public LamBaiTap ToEntity()
        {
            return new LamBaiTap()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                BaiTapId = this.BaiTapId,
                SoLanSai = this.SoLanSai,
                TinhTrang = this.TinhTrang,
                NgayHoanThanh = this.NgayHoanThanh,
                ChiTietTepLam = this.ChiTietTepLam?.Select(x => x.ToEntity()),
                HocVien = this.HocVien?.ToEntity(),
                BaiTap = this.BaiTap?.ToEntity(),
            };
        }
    }
}