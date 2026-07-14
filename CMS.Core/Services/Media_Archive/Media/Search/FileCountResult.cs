using System.Collections.Generic;

namespace CMS.Core.Services.Media
{
    public partial class FileCountResult
    {
        public MediaFilesFilter Filter { get; set; }

        public int Total { get; set; }

        public int Trash { get; set; }

        public int Unassigned { get; set; }

        public int Transient { get; set; }

        public int Orphan { get; set; }

        public IDictionary<int, int> Folders { get; set; }
    }
}
