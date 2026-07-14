using CMS.Core.SharedKernel;
using System.Collections.Generic;

namespace CMS.Core.Entities.Media
{
    public partial class MediaFolder : BaseEntity
    {
        private IEnumerable<MediaFile> _files;
        private IEnumerable<MediaFolder> _children;

        /// <summary>
        /// Gets or sets the parent folder id.
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the parent folder.
        /// </summary>
        public virtual MediaFolder Parent { get; set; }

        /// <summary>
        /// Gets or sets the media folder name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the folder URL part slug.
        /// </summary>
        public string Slug { get; set; } // TBD: localizable (?)

        /// <summary>
        /// Gets or sets a value indicating whether the folder can track relations to entities for containing files.
        /// </summary>
        public bool CanDetectTracks { get; set; }

        /// <summary>
        /// Gets the child folders.
        /// </summary>
		public virtual IEnumerable<MediaFolder> Children
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the media folder metadata as raw JSON string.
        /// </summary>
        public string Metadata { get; set; }

        /// <summary>
        /// (Perf) gets or sets the total number of files in this folder (excluding files from sub-folders))
        /// </summary>
        public int FilesCount { get; set; }

        public string Owner { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the file has been soft deleted
        /// </summary>
        public bool Deleted { get; set; }

        public bool IsPublic { get; set; }

        public string IsProtected { get; set; }

        public string IsPrivate { get; set; }


        /// <summary>
        /// Gets or sets the associated media files.
        /// </summary>
        public virtual IEnumerable<MediaFile> Files
        {
            get; set;
        }
    }
}
