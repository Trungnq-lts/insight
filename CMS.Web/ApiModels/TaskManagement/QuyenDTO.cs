using CMS.Core.Entities.TaskManagement;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class QuyenDTO
    {
        public int Id { get; set; }
        public string TenQuyen { get; set; }
        public static QuyenDTO FromEntity(Quyen item)
        {
            return new QuyenDTO()
            {
                Id = item.Id,
                TenQuyen = item.TenQuyen,
            };
        }
        public Quyen ToEntity()
        {
            return new Quyen()
            {
                Id = this.Id,
                TenQuyen = this.TenQuyen,
            };
        }
    }
}
