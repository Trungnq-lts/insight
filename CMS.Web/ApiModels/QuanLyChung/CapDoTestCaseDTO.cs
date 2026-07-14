using CMS.Core.Entities;
using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class CapDoTestCaseDTO
    {
        public int Id { get; set; }
        public string TenDoKho { get; set; }
        public int TitleNhan { get; set; }

        public static CapDoTestCaseDTO FromEntity(CapDoTestCase capDoTestCase)
        {
            return new CapDoTestCaseDTO
            {
                Id = capDoTestCase.Id,
                TenDoKho = capDoTestCase.TenDoKho,
                TitleNhan = capDoTestCase.TitleNhan,
            };
        }

        public CapDoTestCase ToEntity()
        {
            return new CapDoTestCase
            {
                Id = this.Id,
                TenDoKho = this.TenDoKho,
                TitleNhan = this.TitleNhan,
            };
        }
    }
}
