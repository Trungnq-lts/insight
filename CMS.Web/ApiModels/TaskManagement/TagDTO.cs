using CMS.Core.Entities.TaskManagement;
using System.Collections.Generic;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class TagDTO
    {
        public int Id { get; set; }
        public string TenTag { get; set; }
        public IEnumerable<TagCongViec> TagCongViec { get; set; }
        public static TagDTO FromEntity(Tag item)
        {
            return new TagDTO()
            {
                Id = item.Id,
                TenTag = item.TenTag,
            };
        }
        public Tag ToEntity()
        {
            return new Tag()
            {
                Id = this.Id,
                TenTag = this.TenTag,
            };
        }
    }
}
