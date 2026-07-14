using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;
using System.Collections.Generic;

namespace CMS.Core.Entities.Media
{
    public partial class MediaFile : BaseEntity, ITransient, IHasMedia, IAuditable, ISoftDeletable
    {
        public Guid FileKey { get; set; }

        /// <summary>
        /// Gets or sets the associated folder identifier.
        /// </summary>
        public int? FolderId { get; set; }

        /// <summary>
        /// Gets or sets the associated folder.
        /// </summary>
        public virtual MediaFolder Folder { get; set; }

        /// <summary>
        /// Gets or sets the SEO friendly name of the media file including file extension
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the localizable image ALT text
        /// </summary>
        public string Alt { get; set; }

        /// <summary>
        /// Gets or sets the localizable media file title text
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the (dotless) file extension
        /// </summary>
        public string Extension { get; set; }

        /// <summary>
        /// Gets or sets the file MIME type
        /// </summary>
        public string MimeType { get; set; }

        /// <summary>
        /// Gets or sets the file media type (image, video, audio, document etc.)
        /// </summary>
        public string MediaType { get; set; }

        /// <summary>
        /// Gets or sets the file size in bytes
        /// </summary>
        public int Size { get; set; }

        /// <summary>
        /// Gets or sets the total pixel size of an image (width * height)
        /// </summary>
        public int? PixelSize { get; set; }

        /// <summary>
        /// Gets or sets the file metadata as raw JSON dictionary (width, height, video length, EXIF etc.)
        /// </summary>
        public string Metadata { get; set; }

        /// <summary>
        /// Gets or sets the image width (if file is an image)
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// Gets or sets the image height (if file is an image)
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// Gets or sets the date and time of instance update
        /// </summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the date and time of instance update
        /// </summary>
        public DateTime UpdatedOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the file is transient/preliminary
        /// </summary>
        public bool IsTransient { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the file has been soft deleted
        /// </summary>
        public bool Deleted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the file is hidden
        /// </summary>
        public bool Hidden { get; set; }

        /// <summary>
        /// Internally used for migration stuff only.
        /// 0 = needs migration 'cause existed in previous versions already, 1 = was migrated by migrator, 2 = relations has been detected
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// Gets or sets the media storage identifier
        /// </summary>
        public int? MediaStorageId { get; set; }
        public string Owner { get; set; }
        public string Path { get; set; }

        /// <summary>
        /// Gets or sets the media storage
        /// </summary>
        public virtual MediaStorage MediaStorage { get; set; }
        public virtual IEnumerable<MediaFileBaiLam> MediaFileBaiLams { get; set; }
    }
}
