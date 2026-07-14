using CMS.Core.Features;
using CMS.Core.SharedKernel;
using System;

namespace CMS.Core.Entities.Media
{
    public partial class Download : BaseEntity, ITransient
    {
        /// <summary>
        /// Gets or sets a GUID
        /// </summary>
        public Guid DownloadGuid { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether DownloadUrl property should be used
        /// </summary>
        public bool UseDownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets a download URL
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the entity transient/preliminary
        /// </summary>
        public bool IsTransient { get; set; }

        /// <summary>
        /// Gets or sets the date and time of instance update
        /// </summary>
        public DateTime UpdatedOn { get; set; }

        /// <summary>
        /// Gets or sets the media file identifier
        /// </summary>
        public int? MediaFileId { get; set; }

        /// <summary>
        /// Gets or sets the media file
        /// </summary>
        public virtual MediaFile MediaFile { get; set; }

        /// <summary>
        /// Gets or sets a value indicating the corresponding entity id
        /// </summary>
        public int EntityId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating the corresponding entity name
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// Gets or sets a value the verion info
        /// </summary>
        public string FileVersion { get; set; }

        /// <summary>
        /// Gets or sets a value which contains information about changes of the current download version
        /// </summary>
        public string Changelog { get; set; }
    }
}
