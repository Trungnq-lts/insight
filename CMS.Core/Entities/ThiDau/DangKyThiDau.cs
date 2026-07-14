using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities.ThiDau
{
    public class DangKyThiDau : BaseEntity
    {
        public DateTime NgayDangKy { get; set; }
        public string TenThiDau { get; set; }
        public string Avatar { get; set; }
        public string Gmail { get; set; }
        public string FBAccountID { get; set; }
        public string SDT { get; set; }
        public int SinhNam { get; set; }
        public string NangLucLapTrinh { get; set; }
        public string NgonNguLapTrinh { get; set; }
        public string HocTruongHoc { get; set; }
        public string NgheNghiep { get; set; }
        public string MongMuon { get; set; }
        public virtual IEnumerable<DoiThu> DoiThu { get; set; }
    }
}
