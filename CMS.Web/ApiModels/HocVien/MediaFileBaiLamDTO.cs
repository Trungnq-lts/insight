using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class MediaFileBaiLamDTO
    {
        public int Id { get; set; }
        public int MediaFileId { get; set; }
        public int ChiTietTepLamId { get; set; }
        public MediaFileDTO MediaFile { get; set; }
        public static MediaFileBaiLamDTO FromEntity(MediaFileBaiLam item)
        {
            return new MediaFileBaiLamDTO()
            {
                Id = item.Id,
                MediaFileId = item.MediaFileId,
                ChiTietTepLamId = item.ChiTietTepLamId,
                MediaFile = item.MediaFile != null ? MediaFileDTO.FromEntity(item.MediaFile) : null,
            };
        }
        public MediaFileBaiLam ToEntity()
        {
            return new MediaFileBaiLam()
            {
                Id = this.Id,
                MediaFileId = this.MediaFileId,
                ChiTietTepLamId = this.ChiTietTepLamId,
            };
        }
    }
}