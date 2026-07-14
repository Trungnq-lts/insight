using CMS.Core.Entities.Media;
namespace CMS.Web.ApiModels
{
    public class MediaStorageDTO
    {
        public int Id { get; set; }
        public byte[] Data { get; set; }
        public static MediaStorageDTO FromEntity(MediaStorage item)
        {
            return new MediaStorageDTO()
            {
                Id = item.Id,
                Data = item.Data,
            };
        }
        public MediaStorage ToEntity()
        {
            return new MediaStorage()
            {
                Id = this.Id,
                Data = this.Data,
            };
        }
    }
}