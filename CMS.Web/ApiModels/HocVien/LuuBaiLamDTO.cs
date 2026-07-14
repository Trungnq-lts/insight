using System.Collections.Generic;

namespace CMS.Web.ApiModels
{
    public class LuuBaiLamDTO
    {
        public string NoiDungLam { get; set; }
        public IEnumerable<MediaFileDTO> MediaFiles { get; set; }
    }
}
