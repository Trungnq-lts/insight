using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class ChiTietTepLamDTO
    {
        public int Id { get; set; }
        public int LamBaiTapId { get; set; }
        public int TepYeuCauId { get; set; }
        public int? TroGiangId { get; set; }
        public string BaiLam { get; set; }
        public int TrangThaiTepLamId { get; set; }
        public DateTime ThoiGianTao { get; set; }
        public DateTime ThoiGianCapNhat { get; set; }
        public string NhanXet { get; set; }
        public DateTime? ThoiGianNhanXet { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<MediaFileBaiLamDTO> MediaFileBaiLams { get; set; }

        public static ChiTietTepLamDTO FromEntity(ChiTietTepLam item)
        {
            if (item == null) return null;
            return new ChiTietTepLamDTO()
            {
                Id = item.Id,
                LamBaiTapId = item.LamBaiTapId,
                TepYeuCauId = item.TepYeuCauId,
                TroGiangId = item.TroGiangId,
                BaiLam = item.BaiLam,
                TrangThaiTepLamId = item.TrangThaiTepLamId,
                ThoiGianTao = item.ThoiGianTao,
                ThoiGianCapNhat = item.ThoiGianCapNhat,
                NhanXet = item.NhanXet,
                ThoiGianNhanXet = item.ThoiGianNhanXet,
                IsActive = item.IsActive,
                MediaFileBaiLams = item.MediaFileBaiLams?.Select(MediaFileBaiLamDTO.FromEntity)
            };
        }
        public ChiTietTepLam ToEntity()
        {
            return new ChiTietTepLam()
            {
                Id = this.Id,
                LamBaiTapId = this.LamBaiTapId,
                TepYeuCauId = this.TepYeuCauId,
                TroGiangId = this.TroGiangId,
                BaiLam = this.BaiLam,
                TrangThaiTepLamId = this.TrangThaiTepLamId,
                ThoiGianTao = this.ThoiGianTao,
                ThoiGianCapNhat = this.ThoiGianCapNhat,
                NhanXet = this.NhanXet,
                ThoiGianNhanXet = this.ThoiGianNhanXet,
                IsActive = this.IsActive,
            };
        }
    }
}