using CMS.Core.Entities;
using CMS.Core.Entities.ThiDau;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.ApiModels
{
    public class CodeMauDTO
    {
        public int Id { get; set; }
        public int NgonNguLapTrinhID { get; set; }
        public int BaiDauID { get; set; }
        public string CodeDefault { get; set; }
        public NgonNguLapTrinh NgonNguLapTrinh { get; set; }
        public BaiDau BaiDau { get; set; }
        public static CodeMauDTO FromEntity(CodeMau item)
        {
            return new CodeMauDTO()
            {
                Id = item.Id,
                NgonNguLapTrinhID = item.NgonNguLapTrinhID,
                BaiDauID = item.BaiDauID,
                CodeDefault = item.CodeDefault,
                NgonNguLapTrinh = item.NgonNguLapTrinh,
            };
        }
        public CodeMau ToEntity()
        {
            return new CodeMau()
            {
                Id = this.Id,
                NgonNguLapTrinhID = this.NgonNguLapTrinhID,
                BaiDauID = this.BaiDauID,
                CodeDefault = this.CodeDefault,
                NgonNguLapTrinh = this.NgonNguLapTrinh,
            };
        }
    }
}

