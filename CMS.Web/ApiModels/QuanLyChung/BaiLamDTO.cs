using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class BaiLamDTO
    {
        public int Id { get; set; }
        public int BaiThiDauID { get; set; }
        public int DoiThuID { get; set; }
        public string NoiDungCode { get; set; }
        public DateTime ThoiGianLuuBai { get; set; }
        public int SoTestCasePass { get; set; }
        public double TongThoiGianChay { get; set; }
        public double KetQuaBai { get; set; }
        public DoiThuDTO DoiThu { get; set; }

        public static BaiLamDTO FromEntity(BaiLam baiLam)
        {
            return new BaiLamDTO
            {
                Id = baiLam.Id,
                BaiThiDauID = baiLam.BaiThiDauID,
                DoiThuID = baiLam.DoiThuID,
                NoiDungCode = baiLam.NoiDungCode,
                ThoiGianLuuBai = baiLam.ThoiGianLuuBai,
                SoTestCasePass = baiLam.SoTestCasePass,
                TongThoiGianChay = baiLam.TongThoiGianChay,
                KetQuaBai = baiLam.KetQuaBai,
                DoiThu = DoiThuDTO.FromEntity(baiLam.DoiThu)
            };
        }

        public BaiLam ToEntity()
        {
            return new BaiLam
            {
                Id = this.Id,
                BaiThiDauID = this.BaiThiDauID,
                DoiThuID = this.DoiThuID,
                NoiDungCode = this.NoiDungCode,
                ThoiGianLuuBai = this.ThoiGianLuuBai,
                SoTestCasePass = this.SoTestCasePass,
                TongThoiGianChay = this.TongThoiGianChay,
                KetQuaBai = this.KetQuaBai,
            };
        }
    }
}
