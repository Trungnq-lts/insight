using CMS.Core.Entities.Media;
using System.Collections.Generic;
using System.Linq;
namespace CMS.Web.ApiModels
{
    public class MediaFolderDTO
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public MediaFolderDTO Parent { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public bool CanDetectTracks { get; set; }
        public IEnumerable<MediaFolderDTO> Children { get; set; }
        public string Metadata { get; set; }
        public int FilesCount { get; set; }
        public IEnumerable<MediaFileDTO> Files { get; set; }
        public static MediaFolderDTO FromEntity(MediaFolder item)
        {
            if (item == null)
                return null;
            return new MediaFolderDTO()
            {
                Id = item.Id,
                ParentId = item.ParentId,
                // Parent = item.Parent != null? MediaFolderDTO.FromEntity(item.Parent) : null,
                Name = item.Name,
                Slug = item.Slug,
                CanDetectTracks = item.CanDetectTracks,

                Metadata = item.Metadata,
                FilesCount = item.FilesCount,
                Files = item.Files != null ? item.Files.Select(MediaFileDTO.FromEntity) : null,
                Children = item.Children != null ? item.Children.Select(MediaFolderDTO.FromEntity) : null,
            };
        }
        public MediaFolder ToEntity()
        {
            return new MediaFolder()
            {
                Id = this.Id,
                ParentId = this.ParentId,
                Parent = this.Parent?.ToEntity(),
                Name = this.Name,
                Slug = this.Slug,
                CanDetectTracks = this.CanDetectTracks,

                Metadata = this.Metadata,
                FilesCount = this.FilesCount,

            };
        }
    }
}