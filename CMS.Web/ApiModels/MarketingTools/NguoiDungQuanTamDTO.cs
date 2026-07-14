using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class NguoiDungQuanTamDTO
    {
        public int Id { get; set; }
        public int CreatorId { get; set; }
        public int? UpdaterId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public DateTime TrangThaiSetTime { get; set; }
        public string LinkFacebook { get; set; }
        public string FacebookUserId { get; set; }
        public string HoTen { get; set; }
        public string Sdt { get; set; }
        public int TrangThaiHienTai { get; set; }
        public string GhiChu { get; set; }
        public HocVienDTO Creator { get; set; }
        public HocVienDTO Updater { get; set; }
        public static NguoiDungQuanTamDTO FromEntity(NguoiDungQuanTam item)
        {
            return new NguoiDungQuanTamDTO()
            {
                Id = item.Id,
                CreatorId = item.CreatorId,
                UpdaterId = item.UpdaterId,
                CreatedTime = item.CreatedTime,
                UpdatedTime = item.UpdatedTime,
                TrangThaiSetTime = item.TrangThaiSetTime,
                LinkFacebook = item.LinkFacebook,
                FacebookUserId = item.FacebookUserId,
                HoTen = item.HoTen,
                Sdt = item.Sdt,
                TrangThaiHienTai = item.TrangThaiHienTai,
                GhiChu = item.GhiChu,
                Creator = item.Creator != null ? HocVienDTO.FromEntity(item.Creator) : null,
                Updater = item.Updater != null ? HocVienDTO.FromEntity(item.Updater) : null,
            };
        }
        public NguoiDungQuanTam ToEntity()
        {
            return new NguoiDungQuanTam()
            {
                Id = this.Id,
                CreatorId = this.CreatorId,
                UpdaterId = this.UpdaterId,
                CreatedTime = this.CreatedTime,
                UpdatedTime = this.UpdatedTime,
                TrangThaiSetTime = this.TrangThaiSetTime,
                LinkFacebook = this.LinkFacebook,
                FacebookUserId = this.FacebookUserId,
                HoTen = this.HoTen,
                Sdt = this.Sdt,
                TrangThaiHienTai = this.TrangThaiHienTai,
                GhiChu = this.GhiChu,
            };
        }
    }
}