using CMS.Core.Entities;
using System;

namespace CMS.Web.ApiModels
{
    public class ArgumentDTO
    {
        public int Id { get; set; }
        public int BaiDauID { get; set; }
        public int MucDoUuTien { get; set; }
        public string NoiDung { get; set; }

        public static ArgumentDTO FromEntity(Argument argument)
        {
            return new ArgumentDTO
            {
                Id = argument.Id,
                BaiDauID = argument.BaiDauID,
                MucDoUuTien = argument.MucDoUuTien,
                NoiDung = argument.NoiDung,
            };
        }

        public Argument ToEntity()
        {
            return new Argument
            {
                Id = this.Id,
                BaiDauID = this.BaiDauID,
                MucDoUuTien = this.MucDoUuTien,
                NoiDung = this.NoiDung,
            };
        }
    }
}
