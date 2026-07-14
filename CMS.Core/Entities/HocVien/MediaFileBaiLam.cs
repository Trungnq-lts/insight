using CMS.Core.Entities.Media;
using CMS.Core.SharedKernel;

namespace CMS.Core.Entities
{
    public class MediaFileBaiLam : BaseEntity
    {
        public int MediaFileId { get; set; }
        public int ChiTietTepLamId { get; set; }
        public virtual ChiTietTepLam ChiTietTepLam { get; set; }
        public virtual MediaFile MediaFile { get; set; }
    }
}
