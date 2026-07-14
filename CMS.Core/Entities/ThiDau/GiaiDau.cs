using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.Entities
{
    public class GiaiDau : BaseEntity
    {
        public int TheThucThiDauID { get; set; }
        public string TenGiaiDau { get; set; }
        public string HinhAnh { get; set; }
        public string MoTaNgan { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string DieuLe { get; set; }
        public int SoVong { get; set; }
        public int GioiHanSoDoiThu { get; set; }
        public int GioiHanElo { get; set; }
        public string TrangThai { get; set; }
        public virtual TheThucThiDau TheThucThiDau { get; set; }
        public virtual IEnumerable<NgonNguDau> NgonNguDau { get; set; }
        public virtual IEnumerable<VongDau> VongDau { get; set; }
        public virtual IEnumerable<LichSuThiDau> LichSuThiDau { get; set; }
        public virtual IEnumerable<ThanhTichGiaiDau> ThanhTichGiaiDau { get; set; }
    }
}
