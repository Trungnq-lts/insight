using CMS.Core.Entities;
using System;
namespace CMS.Web.ApiModels
{
    public class TinNhanDTO
    {
        public int Id { get; set; }
        public int MauTinNhanId { get; set; }
        public int CreatorId { get; set; }
        public int? UpdaterId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string NoiDung { get; set; }
        public int ThuTu { get; set; }
        public HocVienDTO Creator { get; set; }
        public HocVienDTO Updater { get; set; }
        public MauTinNhanDTO MauTinNhan { get; set; }
        public static TinNhanDTO FromEntity(TinNhan item)
        {
            return new TinNhanDTO()
            {
                Id = item.Id,
                MauTinNhanId = item.MauTinNhanId,
                CreatorId = item.CreatorId,
                UpdaterId = item.UpdaterId,
                CreatedTime = item.CreatedTime,
                UpdatedTime = item.UpdatedTime,
                NoiDung = item.NoiDung,
                ThuTu = item.ThuTu,
                //Creator = item.Creator != null? HocVienDTO.FromEntity(item.Creator) : null,
                //Updater = item.Updater != null? HocVienDTO.FromEntity(item.Updater) : null,
                //MauTinNhan = item.MauTinNhan != null? MauTinNhanDTO.FromEntity(item.MauTinNhan) : null,
            };
        }
        public TinNhan ToEntity()
        {
            return new TinNhan()
            {
                Id = this.Id,
                MauTinNhanId = this.MauTinNhanId,
                CreatorId = this.CreatorId,
                UpdaterId = this.UpdaterId,
                CreatedTime = this.CreatedTime,
                UpdatedTime = this.UpdatedTime,
                NoiDung = this.NoiDung,
                ThuTu = this.ThuTu,
                //Creator = this.Creator?.ToEntity(),
                //Updater = this.Updater?.ToEntity(),
                //MauTinNhan = this.MauTinNhan?.ToEntity(),
            };
        }
    }
}