using CMS.Core.Entities.ThiDau;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class DoiThu : BaseEntity
    {
        public int HocVienID { get; set; }
        public int DangKyThiDauID { get; set; }
        public int EloRankID { get; set; }
        public int SoEloHienTai { get; set; }
        public virtual IEnumerable<DuVongDau> DuVongDau { get; set; }
        public virtual IEnumerable<BaiLam> BaiLam { get; set; }
        public virtual HocVien HocVien { get; set; }
        public virtual DangKyThiDau DangKyThiDau { get; set; }
        public virtual EloRank EloRank { get; set; }
        public virtual IEnumerable<LichSuThiDau> LichSuThiDau { get; set; }
    }
}
