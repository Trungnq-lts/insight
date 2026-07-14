using CMS.Core.Entities.Chat;
using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class HocVien : BaseEntity
    {
        public int? QuanHuyenId { get; set; }
        public int? TinhThanhId { get; set; }
        public int? XaPhuongId { get; set; }

        public int? TruongDaiHocId { get; set; }
        [MaxLength(50)]
        public string HoTen { get; set; }
        [Column(TypeName = "Date")]
        public DateTime? NgaySinh { get; set; }
        [MaxLength(20)]
        public string Sdt { get; set; }
        [MaxLength(20)]
        public string Cmtnd { get; set; }
        [MaxLength(500)]
        public string DiaChi { get; set; }
        public string LinkAnhCaNhan { get; set; }
        public string LinkAnhMatTruoc { get; set; }
        public string LinkAnhMatSau { get; set; }
        public bool BietQuaFaceBook { get; set; }
        public bool BietQuaWeb { get; set; }
        public bool BietQuaGioiThieu { get; set; }
        [MaxLength(150)]
        public string TenNguoiGioiThieu { get; set; }
        [MaxLength(150)]
        public string Account { get; set; }
        [MaxLength(150)]
        public string Email { get; set; }
        [MaxLength(200)]
        public string LinkFaceBook { get; set; }
        [MaxLength(200)]
        public string LinkSkype { get; set; }
        [MaxLength(200)]
        public string LinkZalo { get; set; }
        public bool DaDienDu { get; set; }
        public bool? DaMarketing { get; set; }
        public string TenKhoa { get; set; }
        public int? NamThu { get; set; }
        public bool Locked { get; set; }
        public virtual IEnumerable<DangKyHoc> DangKyHoc { get; set; }
        //public virtual IEnumerable<DiemDanhHocVien> DiemDanhHocVien { get; set; }
        public virtual TruongDaiHoc TruongDaiHoc { get; set; }
        public virtual TinhThanh TinhThanh { get; set; }
        public virtual QuanHuyen QuanHuyen { get; set; }
        public virtual XaPhuong XaPhuong { get; set; }
        public virtual IEnumerable<LamBaiTap> LamBaiTap { get; set; }
        public virtual IEnumerable<LichHoc> LichHoc { get; set; }
        public virtual IEnumerable<TienDoHoc> TienDoHoc { get; set; }
        public virtual IEnumerable<TrangThaiHocVien> TrangThaiHocVien { get; set; }
        public virtual IEnumerable<LyDoHocVienThamGia> LyDoHocVienThamGia { get; set; }
        public virtual IEnumerable<ThongTin> ThongTin { get; set; }
        public virtual IEnumerable<TuongTac> TuongTac { get; set; }
        public virtual IEnumerable<TaiKhoanMXH> TaiKhoanMXH { get; set; }
        public virtual IEnumerable<Participant> Participants { get; set; }
        public virtual IEnumerable<BaiThi> BaiThis { get; set; }
        public virtual IEnumerable<DanhGiaBaiTap> DanhGiaBaiTap { get; set; }
        public virtual IEnumerable<ThanhVienDuAn> ThanhVienDuAn { get; set; }
        public virtual IEnumerable<PhanCongTroGiang> PhanCongHocViens { get; set; }
        public virtual IEnumerable<PhanCongTroGiang> PhanCongTroGiangs { get; set; }
        public virtual IEnumerable<NhanVienTrungTam> NhanVienTrungTams { get; set; }
        public virtual IEnumerable<ChatBot> ChatBots { get; set; }
        public virtual IEnumerable<ConversationData> ConversationDatas { get; set; }
        public virtual IEnumerable<DanhGiaHocVien> DanhGiaHocViens { get; set; }
        public virtual IEnumerable<HocVien> HocViens { get; set; }
        public virtual IEnumerable<DoiThu> DoiThus { get; set; }
    }
}
