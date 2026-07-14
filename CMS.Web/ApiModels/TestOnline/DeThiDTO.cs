using CMS.Core.Entities;
using CMS.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class DeThiDTO
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string TenDeThi { get; set; }
        public int? LinhVucThiId { get; set; }
        public string MoTa { get; set; }
        public DateTime? ThoiGianHieuLuc { get; set; }
        public DateTime? NgayTao { get; set; }
        public bool HienThiSoThuTu { get; set; }
        public bool IsActive { get; set; }
        public bool IsShowPublic { get; set; }
        public int? SoCau { get; set; }
        public int? ThoiGianLamBai { get; set; }
        public bool LaVoHanHieuLuc { get; set; }
        public int? PhuongThucTao { get; set; }
        public bool BaoNgayKetQua { get; set; }
        public int SoBaiNop { get; set; }
        public bool? DaChamXong { get; set; }
        public int TrangThaiXuatBan { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public string MetaRobots { get; set; }
        public string MetaUrl { get; set; }
        public string MetaImage { get; set; }
        public TrangThaiDeThi TrangThaiDeThi { get; set; }
        public LinhVucThiDTO LinhVucThi { get; set; }
        public IEnumerable<ChiTietDeThiDTO> ChiTietDeThi { get; set; }
        public IEnumerable<BaiThiDTO> BaiThi { get; set; }
        public IEnumerable<HienThiDeThiDTO> HienThiDeThi { get; set; }
        public IEnumerable<NguonDeThiDTO> NguonDeThi { get; set; }
        public IEnumerable<CauHinhDoKhoDTO> CauHinhDoKho { get; set; }
        public static DeThiDTO FromEntity(DeThi item)
        {
            if (item == null)
                return null;
            return new DeThiDTO()
            {
                Id = item.Id,
                Guid = item.Guid,
                LinhVucThiId = item.LinhVucThiId,
                TenDeThi = item.TenDeThi,
                MoTa = item.MoTa,
                ThoiGianHieuLuc = item.ThoiGianHieuLuc,
                NgayTao = item.NgayTao,
                HienThiSoThuTu = item.HienThiSoThuTu,
                IsActive = item.IsActive,
                IsShowPublic = item.IsShowPublic,
                SoCau = item.SoCau,
                ThoiGianLamBai = item.ThoiGianLamBai,
                LaVoHanHieuLuc = item.LaVoHanHieuLuc,
                PhuongThucTao = item.PhuongThucTao,
                BaoNgayKetQua = item.BaoNgayKetQua,
                TrangThaiXuatBan = item.TrangThaiXuatBan,
                MetaDescription = item.MetaDescription,
                MetaImage = item.MetaImage,
                MetaRobots = item.MetaRobots,
                MetaTitle = item.MetaTitle,
                MetaUrl = item.MetaUrl,
                LinhVucThi = item.LinhVucThi != null ? LinhVucThiDTO.FromEntity(item.LinhVucThi) : null,
                ChiTietDeThi = item.ChiTietDeThi?.Select(ChiTietDeThiDTO.FromEntity)
                .OrderBy(x => x.ThuTu),
                NguonDeThi = item.NguonDeThi?.Select(NguonDeThiDTO.FromEntity),
                HienThiDeThi = item.HienThiDeThi?.Select(HienThiDeThiDTO.FromEntity),
                CauHinhDoKho = item.CauHinhDoKho?.Select(CauHinhDoKhoDTO.FromEntity),
                BaiThi = item.BaiThi?.Select(BaiThiDTO.FromEntity),
            };
        }
        public DeThi ToEntity()
        {
            return new DeThi()
            {
                Id = this.Id,
                Guid = this.Guid,
                LinhVucThiId = this.LinhVucThiId,
                TenDeThi = this.TenDeThi,
                MoTa = this.MoTa,
                HienThiSoThuTu = this.HienThiSoThuTu,
                ThoiGianHieuLuc = this.ThoiGianHieuLuc,
                NgayTao = this.NgayTao,
                IsActive = this.IsActive,
                IsShowPublic = this.IsShowPublic,
                SoCau = this.SoCau,
                ThoiGianLamBai = this.ThoiGianLamBai,
                LaVoHanHieuLuc = this.LaVoHanHieuLuc,
                PhuongThucTao = this.PhuongThucTao,
                BaoNgayKetQua = this.BaoNgayKetQua,
                TrangThaiXuatBan = this.TrangThaiXuatBan,
                MetaDescription = this.MetaDescription,
                MetaImage = this.MetaImage,
                MetaRobots = this.MetaRobots,
                MetaTitle = this.MetaTitle,
                MetaUrl = this.MetaUrl,
                ChiTietDeThi = this.ChiTietDeThi?.Select(x => x.ToEntity()),
                NguonDeThi = this.NguonDeThi?.Select(x => x.ToEntity()),
                HienThiDeThi = this.HienThiDeThi?.Select(x => x.ToEntity()),
                CauHinhDoKho = this.CauHinhDoKho?.Select(x => x.ToEntity()),
            };
        }
    }
}