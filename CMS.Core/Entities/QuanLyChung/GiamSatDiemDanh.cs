using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Core.Entities
{
    public class GiamSatDiemDanh : BaseEntity
    {
        [Column(TypeName = "Date")]
        public DateTime NgayDiemDanh { get; set; }
        public int SoLuongHocVienTroGiangCheckCaSang { get; set; }
        public int SoLuongHocVienOnlineCaSang { get; set; }
        public int SoLuongHocVienTroGiangCheckCaChieu { get; set; }
        public int SoLuongHocVienOnlineCaChieu { get; set; }
        public int SoLuongHocVienTroGiangCheckCaToi { get; set; }
        public int SoLuongHocVienOnlineCaToi { get; set; }
    }
}
