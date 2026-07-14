using CMS.Core.Entities.TaskManagement;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class CongViecDTO
    {
        public int Id { get; set; }
        public int? DuAnId { get; set; }
        public DuAnDTO DuAn { get; set; }
        public int? TrangThaiId { get; set; }
        public TrangThaiDTO TrangThai { get; set; }
        public int? LoaiCongViecId { get; set; }
        public string TenCongViec { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime NgayHetHan { get; set; }
        public double TyLeHoanThanh { get; set; }
        public string MoTaCongViec { get; set; }
        public string LienHe { get; set; }
        public string DoUuTien { get; set; }
        public DateTime? NgayHoanThanh { get; set; }
        public DateTime? NgayCapNhat { get; set; }
        public bool IsActive { get; set; }
        //nguoi tao ra cong viec
        public int? ThanhVienDuAnId { get; set; }
        public int? SoLuongChiTietCongViec { get; set; }
        public int? SoLuongChiTietCongViecHoanThanh { get; set; }
        public IEnumerable<ChiTietCongViecDTO> ChiTietCongViec { get; set; }
        public IEnumerable<PhanViecDTO> PhanViec { get; set; }
        public LoaiCongViecDTO LoaiCongViec { get; set; }
        public IEnumerable<TagCongViecDTO> TagCongViec { get; set; }
        public static CongViecDTO FromEntity(CongViec item)
        {
            return new CongViecDTO()
            {
                Id = item.Id,
                DuAnId = item.DuAnId,
                TrangThaiId = item.TrangThaiId,
                LoaiCongViecId = item.LoaiCongViecId,
                TenCongViec = item.TenCongViec,
                LienHe = item.LienHe,
                NgayTao = item.NgayTao,
                NgayHetHan = item.NgayHetHan,
                TyLeHoanThanh = item.TyLeHoanThanh,
                MoTaCongViec = item.MoTaCongViec,
                DoUuTien = item.DoUuTien,
                NgayHoanThanh = item.NgayHoanThanh,
                NgayCapNhat = item.NgayCapNhat,
                IsActive = item.IsActive,
                ThanhVienDuAnId = item.ThanhVienDuAnId,
                LoaiCongViec = item.LoaiCongViec != null ? LoaiCongViecDTO.FromEntity(item.LoaiCongViec) : null,
                ChiTietCongViec = item.ChiTietCongViec?.Select(x => ChiTietCongViecDTO.FromEntity(x)),
                PhanViec = item.PhanViec?.Select(x => PhanViecDTO.FromEntity(x)),
                TagCongViec = item.TagCongViec?.Select(x => TagCongViecDTO.FromEntity(x)),
            };
        }
        public CongViec ToEntity()
        {
            return new CongViec()
            {
                Id = this.Id,
                DuAnId = this.DuAnId,
                TrangThaiId = this.TrangThaiId,
                LoaiCongViecId = this.LoaiCongViecId,
                TenCongViec = this.TenCongViec,
                LienHe = this.LienHe,
                NgayTao = this.NgayTao,
                NgayHetHan = this.NgayHetHan,
                TyLeHoanThanh = this.TyLeHoanThanh,
                MoTaCongViec = this.MoTaCongViec,
                DoUuTien = this.DoUuTien,
                NgayHoanThanh = this.NgayHoanThanh,
                NgayCapNhat = this.NgayCapNhat,
                IsActive = this.IsActive,
                ThanhVienDuAnId = this.ThanhVienDuAnId,

            };
        }
    }
}
