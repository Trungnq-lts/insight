using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class LyDoThamGiaDTO
    {
        public int Id { get; set; }
        public string NoiDungLyDo { get; set; }
        public IEnumerable<LyDoHocVienThamGiaDTO> LyDoHocVienThamGia { get; set; }

        public static LyDoThamGiaDTO FromEntity(LyDoThamGia item)
        {
            return new LyDoThamGiaDTO()
            {
                Id = item.Id,
                NoiDungLyDo = item.NoiDungLyDo,
                //LyDoHocVienThamGia = item.LyDoHocVienThamGia?.Select(LyDoHocVienThamGiaDTO.FromEntity),
            };
        }
        public LyDoThamGia ToEntity()
        {
            return new LyDoThamGia()
            {
                Id = this.Id,
                NoiDungLyDo = this.NoiDungLyDo
            };
        }
    }
}
