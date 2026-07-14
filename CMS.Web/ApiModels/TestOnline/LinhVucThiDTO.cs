using CMS.Core.Entities;
namespace CMS.Web.ApiModels
{
    public class LinhVucThiDTO
    {
        public int Id { get; set; }
        public string TenLinhVucThi { get; set; }
        public static LinhVucThiDTO FromEntity(LinhVucThi item)
        {
            return new LinhVucThiDTO()
            {
                Id = item.Id,
                TenLinhVucThi = item.TenLinhVucThi,
            };
        }
        public LinhVucThi ToEntity()
        {
            return new LinhVucThi()
            {
                Id = this.Id,
                TenLinhVucThi = this.TenLinhVucThi,
            };
        }
    }
}