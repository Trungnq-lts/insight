using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class FileUpload : BaseEntity
    {
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string FileSize { get; set; }
        public string FilePath { get; set; }
        public string FileKey { get; set; }
        public string FileDescription { get; set; }
    }
}
