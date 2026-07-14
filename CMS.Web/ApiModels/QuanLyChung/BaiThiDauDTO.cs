using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class BaiThiDauDTO
    {
        public int Id { get; set; }
        public int VongDauID { get; set; }
        public int BaiDauID { get; set; }
        public int ThuTu { get; set; }
        public double TongDiem { get; set; }
        public int SoTestCase { get; set; }
        public IEnumerable<BaiLamDTO> BaiLam { get; set; }

        public static BaiThiDauDTO FromEntity(BaiThiDau baiThiDau)
        {
            return new BaiThiDauDTO
            {
                Id = baiThiDau.Id,
                VongDauID = baiThiDau.VongDauID,
                BaiDauID = baiThiDau.BaiDauID,
                ThuTu = baiThiDau.ThuTu,
                TongDiem = baiThiDau.TongDiem,
                SoTestCase = baiThiDau.SoTestCase,
                BaiLam = baiThiDau.BaiLam == null ? null: baiThiDau.BaiLam.Select(BaiLamDTO.FromEntity)
            };
        }

        public BaiThiDau ToEntity()
        {
            return new BaiThiDau
            {
                Id = this.Id,
                VongDauID = this.VongDauID,
                BaiDauID = this.BaiDauID,
                ThuTu = this.ThuTu,
                TongDiem = this.TongDiem,
                SoTestCase = this.SoTestCase,
            };
        }
    }
}
