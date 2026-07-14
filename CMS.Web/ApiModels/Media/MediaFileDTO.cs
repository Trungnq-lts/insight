using CMS.Core.Entities.Media;
using System;
namespace CMS.Web.ApiModels
{
    public class MediaFileDTO
    {
        public int Id { get; set; }
        public Guid FileKey { get; set; }
        public int? FolderId { get; set; }
        public MediaFolderDTO Folder { get; set; }
        public string Name { get; set; }
        public string Alt { get; set; }
        public string Title { get; set; }
        public string Extension { get; set; }
        public string MimeType { get; set; }
        public string MediaType { get; set; }
        public int Size { get; set; }
        public int? PixelSize { get; set; }
        public string Metadata { get; set; }
        public int? Width { get; set; }
        public int? Height { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public bool IsTransient { get; set; }
        public bool Deleted { get; set; }
        public bool Hidden { get; set; }
        public int Version { get; set; }
        public int? MediaStorageId { get; set; }
        public string Owner { get; set; }
        public MediaStorageDTO MediaStorage { get; set; }
        public static MediaFileDTO FromEntity(MediaFile item)
        {
            return new MediaFileDTO()
            {
                Id = item.Id,
                FileKey = item.FileKey,
                FolderId = item.FolderId,
                // Folder = item.Folder != null? MediaFolderDTO.FromEntity(item.Folder) : null,
                Name = item.Name,
                Alt = item.Alt,
                Title = item.Title,
                Extension = item.Extension,
                MimeType = item.MimeType,
                MediaType = item.MediaType,
                Size = item.Size,
                PixelSize = item.PixelSize,
                Metadata = item.Metadata,
                Width = item.Width,
                Height = item.Height,
                CreatedOn = item.CreatedOn,
                UpdatedOn = item.UpdatedOn,
                IsTransient = item.IsTransient,
                Deleted = item.Deleted,
                Hidden = item.Hidden,
                Version = item.Version,
                Owner = item.Owner,
                MediaStorageId = item.MediaStorageId,
                MediaStorage = item.MediaStorage != null ? MediaStorageDTO.FromEntity(item.MediaStorage) : null,
            };
        }
        public MediaFile ToEntity()
        {
            return new MediaFile()
            {
                Id = this.Id,
                FileKey = this.FileKey,
                FolderId = this.FolderId,
                Folder = this.Folder?.ToEntity(),
                Name = this.Name,
                Alt = this.Alt,
                Title = this.Title,
                Extension = this.Extension,
                MimeType = this.MimeType,
                MediaType = this.MediaType,
                Size = this.Size,
                PixelSize = this.PixelSize,
                Metadata = this.Metadata,
                Width = this.Width,
                Height = this.Height,
                CreatedOn = this.CreatedOn,
                UpdatedOn = this.UpdatedOn,
                IsTransient = this.IsTransient,
                Deleted = this.Deleted,
                Hidden = this.Hidden,
                Version = this.Version,
                Owner = this.Owner,
                MediaStorageId = this.MediaStorageId,
                MediaStorage = this.MediaStorage?.ToEntity(),
            };
        }
    }
}