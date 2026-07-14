using CMS.Core.SharedKernel;

namespace CMS.Core.Entities.Media
{
    public partial class MediaStorage : BaseEntity
    {
        /// <summary>
        /// Binary data
        /// </summary>
        public byte[] Data { get; set; }
    }
}
