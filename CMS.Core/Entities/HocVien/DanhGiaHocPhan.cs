using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class DanhGiaHocPhan : BaseEntity
    {
        public int PhanCongTroGiangId { get; set; }
        public int KhoaMonHocId { get; set; }
        [MaxLength(200)]
        public string DanhGia { get; set; }
        public int Diem { get; set; }
        public DateTime ThoiGianDanhGia { get; set; }
        public virtual PhanCongTroGiang PhanCongTroGiang { get; set; }
        public virtual KhoaMonHoc KhoaMonHoc { get; set; }
    }
}
