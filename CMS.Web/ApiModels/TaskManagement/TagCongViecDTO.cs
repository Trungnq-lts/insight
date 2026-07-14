using CMS.Core.Entities.TaskManagement;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class TagCongViecDTO
    {
        public int Id { get; set; }
        public int? CongViecId { get; set; }
        public CongViecDTO CongViec { get; set; }
        public int? TagId { get; set; }
        public TagDTO Tag { get; set; }
        public static TagCongViecDTO FromEntity(TagCongViec item)
        {
            return new TagCongViecDTO()
            {
                Id = item.Id,
                CongViecId = item.CongViecId,
                TagId = item.TagId,
                Tag = item.Tag != null ? TagDTO.FromEntity(item.Tag) : null,
            };
        }
        public TagCongViec ToEntity()
        {
            return new TagCongViec()
            {
                Id = this.Id,
                CongViecId = this.CongViecId,
                TagId = this.TagId

            };
        }
    }
}
