using System.Collections.Generic;
namespace CMS.Web.ApiModels
{
    public class GiamSatHocTapDTO
    {
        public int Id { get; set; }
        public int? KhoaHocId { get; set; }
        public int? HocVienId { get; set; }
        public string TenHocVien { get; set; }
        public string LinkAnhCaNhan { get; set; }
        public string Account { get; set; }
        public string TenKhoaHoc { get; set; }
        public string TenLopHoc { get; set; }
        public int SoMonToiDa { get; set; }
        public int SoBaiDung { get; set; }
        public int SoBaiSai { get; set; }
        public int SoBaiDoi { get; set; }
        public int SoBaiChuaLam { get; set; }
        public int SoBaiDaLam { get; set; }
        public string TrungTam { get; set; }
        public HocVienDTO TroGiang { get; set; }
        public IEnumerable<MonHocDTO> MonHoc { get; set; }
    }
}