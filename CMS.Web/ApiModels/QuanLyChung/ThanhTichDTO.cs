using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class ThanhTichDTO
    {
        public int Id { get; set; }
        public string TenThanhTich { get; set; }
        public int ThuHangTu { get; set; }
        public int ThuHangDen { get; set; }

        public static ThanhTichDTO FromEntity(ThanhTich thanhTich)
        {
            return new ThanhTichDTO
            {
                Id = thanhTich.Id,
                TenThanhTich = thanhTich.TenThanhTich,
                ThuHangTu = thanhTich.ThuHangTu,
                ThuHangDen = thanhTich.ThuHangDen,
            };
        }

        public ThanhTich ToEntity()
        {
            return new ThanhTich
            {
                Id = this.Id,
                TenThanhTich = this.TenThanhTich,
                ThuHangTu = this.ThuHangTu,
                ThuHangDen = this.ThuHangDen,
            };
        }
    }
}
