using CMS.Core.Interfaces.Features;
using CMS.Core.SharedKernel;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Core.Entities
{
    public class NguoiDungQuanTam : BaseEntity, IAuthorable
    {
        public int CreatorId { get; set; }
        public int? UpdaterId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public DateTime TrangThaiSetTime { get; set; }
        public string LinkFacebook { get; set; }
        public string FacebookUserId { get; set; }
        public string HoTen { get; set; }
        [MaxLength(20)]
        public string Sdt { get; set; }
        public int TrangThaiHienTai { get; set; }
        public string GhiChu { get; set; }
        public virtual HocVien Creator { get; set; }
        public virtual HocVien Updater { get; set; }
    }
}
