using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class ThanhTichDatDuocDTO
    {
        public int Id { get; set; }
        public int ThanhTichGaiDauID { get; set; }
        public int LichSuThiDauID { get; set; }
        public string ThuHangDatDuoc { get; set; }

        public static ThanhTichDatDuocDTO FromEntity(ThanhTichDatDuoc thanhTichDatDuoc)
        {
            return new ThanhTichDatDuocDTO
            {
                Id = thanhTichDatDuoc.Id,
                ThanhTichGaiDauID = thanhTichDatDuoc.ThanhTichGaiDauID,
                LichSuThiDauID = thanhTichDatDuoc.LichSuThiDauID,
                ThuHangDatDuoc = thanhTichDatDuoc.ThuHangDatDuoc,
            };
        }

        public ThanhTichDatDuoc ToEntity()
        {
            return new ThanhTichDatDuoc
            {
                Id = this.Id,
                ThanhTichGaiDauID = this.ThanhTichGaiDauID,
                LichSuThiDauID = this.LichSuThiDauID,
                ThuHangDatDuoc = this.ThuHangDatDuoc,
            };
        }
    }
}
