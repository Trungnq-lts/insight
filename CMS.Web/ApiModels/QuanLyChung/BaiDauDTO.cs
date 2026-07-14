using CMS.Core.Entities;
using CMS.Core.Entities.ThiDau;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class BaiDauDTO
    {
        public int Id { get; set; }
        public int VongDauID { get; set; }
        public int CapDoBaiDauID { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public string GoiY { get; set; }
        public string LyThuyet { get; set; }
        public string HuongDan { get; set; }
        public string ResultBaiDau { get; set; }
        public int SoTestCase { get; set; }
        public VongDau VongDau { get; set; }
        public CapDoBaiDau CapDoBaiDau { get; set; }
        public IEnumerable<TestCaseDTO> TestCase { get; set; }
        public IEnumerable<BaiThiDau> BaiThiDau { get; set; }
        public IEnumerable<CodeMauDTO> CodeMau { get; set; }
        public static BaiDauDTO FromEntity(BaiDau item)
        {
            return new BaiDauDTO()
            {
                Id = item.Id,
                VongDauID = item.VongDauID,
                CapDoBaiDauID = item.CapDoBaiDauID,
                TieuDe = item.TieuDe,
                NoiDung = item.NoiDung,
                GoiY = item.GoiY,
                LyThuyet = item.LyThuyet,
                HuongDan = item.HuongDan,
                ResultBaiDau = item.ResultBaiDau,
                SoTestCase = item.SoTestCase,
                VongDau = item.VongDau,
                CapDoBaiDau = item.CapDoBaiDau,
                TestCase = item.TestCase?.Select(TestCaseDTO.FromEntity),
                BaiThiDau = item.BaiThiDau,
                CodeMau = item.CodeMau?.Select(CodeMauDTO.FromEntity),
            };
        }
        public BaiDau ToEntity()
        {
            return new BaiDau()
            {
                Id = this.Id,
                VongDauID = this.VongDauID,
                CapDoBaiDauID = this.CapDoBaiDauID,
                TieuDe = this.TieuDe,
                NoiDung = this.NoiDung,
                GoiY = this.GoiY,
                LyThuyet = this.LyThuyet,
                HuongDan = this.HuongDan,
                ResultBaiDau = this.ResultBaiDau,
                SoTestCase = this.SoTestCase,
                VongDau = this.VongDau,
                CapDoBaiDau = this.CapDoBaiDau,
                TestCase = this.TestCase?.Select(x => x.ToEntity()),
                BaiThiDau = this.BaiThiDau,
                CodeMau = this.CodeMau?.Select(x => x.ToEntity()),
            };
        }
    }
}

