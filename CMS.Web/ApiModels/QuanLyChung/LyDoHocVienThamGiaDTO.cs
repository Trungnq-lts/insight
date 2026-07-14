using CMS.Core.Entities;

namespace CMS.Web.ApiModels
{
    public class LyDoHocVienThamGiaDTO
    {
        public int Id { get; set; }
        public int HocVienId { get; set; }
        public int LyDoThamGiaId { get; set; }
        public string Mota { get; set; }
        public HocVienDTO HocVien { get; set; }
        public LyDoThamGiaDTO LyDoThamGia { get; set; }

        public static LyDoHocVienThamGiaDTO FromEntity(LyDoHocVienThamGia item)
        {
            return new LyDoHocVienThamGiaDTO()
            {
                Id = item.Id,
                HocVienId = item.HocVienId,
                LyDoThamGiaId = item.LyDoThamGiaId,
                Mota = item.Mota,
                //HocVien = item.HocVien != null ? HocVienDTO.FromEntity(item.HocVien) : null,
                LyDoThamGia = item.LyDoThamGia != null ? LyDoThamGiaDTO.FromEntity(item.LyDoThamGia) : null
            };
        }
        public LyDoHocVienThamGia ToEntity()
        {
            return new LyDoHocVienThamGia()
            {
                Id = this.Id,
                HocVienId = this.HocVienId,
                LyDoThamGiaId = this.LyDoThamGiaId,
                Mota = this.Mota,
                HocVien = this.HocVien?.ToEntity(),
                LyDoThamGia = this.LyDoThamGia?.ToEntity()
            };
        }
    }
}
