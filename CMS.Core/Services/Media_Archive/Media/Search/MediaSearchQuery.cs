using CMS.Core.Entities.Media;

namespace CMS.Core.Services.Media
{
    public partial class MediaFilesFilter
    {
        public string[] MediaTypes { get; set; }

        public string[] MimeTypes { get; set; }

        public string[] Extensions { get; set; }

        public int[] Tags { get; set; }

        public bool? Hidden { get; set; }

        public bool? Deleted { get; set; }

        public string Term { get; set; }

        public bool ExactMatch { get; set; }

        public bool IncludeAltForTerm { get; set; }
    }

    public partial class MediaSearchQuery : MediaFilesFilter
    {
        public int? FolderId { get; set; }

        public bool DeepSearch { get; set; }


        public int PageIndex { get; set; }

        public int PageSize { get; set; } = int.MaxValue;

        public string SortBy { get; set; } = nameof(MediaFile.Name);

        public bool SortDescending { get; set; }
    }
}
