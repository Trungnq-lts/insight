using CMS.Core.Entities;
using CMS.Core.Entities.ThiDau;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class TestCaseDTO
    {
        public int Id { get; set; }
        public int BaiDauID { get; set; }
        public int ThuTu { get; set; }
        public string Output { get; set; }
        public string Input { get; set; }
        public double ThoiGianGioiHan { get; set; }
        public static TestCaseDTO FromEntity(TestCase item)
        {
            return new TestCaseDTO()
            {
                Id = item.Id,
                BaiDauID = item.BaiDauID,
                ThuTu = item.ThuTu,
                Output = item.Output,
                ThoiGianGioiHan = item.ThoiGianGioiHan,
                Input = item.Input,
            };
        }
        public TestCase ToEntity()
        {
            return new TestCase()
            {

                Id = this.Id,
                BaiDauID = this.BaiDauID,
                ThuTu = this.ThuTu,
                Output = this.Output,
                ThoiGianGioiHan = this.ThoiGianGioiHan,
                Input = this.Input,
            };
        }
    }
}

