using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class ChayTestCaseDTO
    {
        public int Id { get; set; }
        public int BaiLamID { get; set; }
        public int TestCaseID { get; set; }
        public string KetQua { get; set; }
        public double ThoiGianChay { get; set; }

        public static ChayTestCaseDTO FromEntity(ChayTestCase chayTestCase)
        {
            return new ChayTestCaseDTO
            {
                Id = chayTestCase.Id,
                BaiLamID = chayTestCase.BaiLamID,
                TestCaseID = chayTestCase.TestCaseID,
                KetQua = chayTestCase.KetQua,
                ThoiGianChay = chayTestCase.ThoiGianChay,
            };
        }

        public ChayTestCase ToEntity()
        {
            return new ChayTestCase
            {
                Id = this.Id,
                BaiLamID = this.BaiLamID,
                TestCaseID = this.TestCaseID,
                KetQua = this.KetQua,
                ThoiGianChay = this.ThoiGianChay,
            };
        }
    }
}
