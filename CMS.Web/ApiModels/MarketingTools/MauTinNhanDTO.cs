using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class MauTinNhanDTO
    {
        public int Id { get; set; }
        public int CreatorId { get; set; }
        public int? UpdaterId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string TenMau { get; set; }
        public string GhiChu { get; set; }
        public HocVienDTO Creator { get; set; }
        public HocVienDTO Updater { get; set; }
        public IEnumerable<TinNhanDTO> TinNhans { get; set; }
        public static MauTinNhanDTO FromEntity(MauTinNhan item)
        {
            return new MauTinNhanDTO()
            {
                Id = item.Id,
                CreatorId = item.CreatorId,
                UpdaterId = item.UpdaterId,
                CreatedTime = item.CreatedTime,
                UpdatedTime = item.UpdatedTime,
                TenMau = item.TenMau,
                GhiChu = item.GhiChu,
                Creator = item.Creator != null ? HocVienDTO.FromEntity(item.Creator) : null,
                Updater = item.Updater != null ? HocVienDTO.FromEntity(item.Updater) : null,
                TinNhans = item.TinNhans?.Select(TinNhanDTO.FromEntity),
            };
        }
        public MauTinNhan ToEntity()
        {
            return new MauTinNhan()
            {
                Id = this.Id,
                CreatorId = this.CreatorId,
                UpdaterId = this.UpdaterId,
                CreatedTime = this.CreatedTime,
                UpdatedTime = this.UpdatedTime,
                TenMau = this.TenMau,
                GhiChu = this.GhiChu,
                //Creator = this.Creator?.ToEntity(),
                //Updater = this.Updater?.ToEntity(),
                TinNhans = this.TinNhans?.Select(x => x.ToEntity()),
            };
        }
    }
}