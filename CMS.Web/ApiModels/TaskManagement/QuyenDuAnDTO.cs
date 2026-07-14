using CMS.Core.Entities.TaskManagement;

namespace CMS.Web.ApiModels.TaskManagement
{
    public class QuyenDuAnDTO
    {
        public int Id { get; set; }
        public int DuAnId { get; set; }
        public int? QuyenId { get; set; }
        public QuyenDTO Quyen { get; set; }
        public static QuyenDuAnDTO FromEntity(QuyenDuAn item)
        {
            return new QuyenDuAnDTO()
            {
                Id = item.Id,
                DuAnId = item.DuAnId,
                QuyenId = item.QuyenId,
                Quyen = item.Quyen != null ? QuyenDTO.FromEntity(item.Quyen) : null,

            };
        }
        public QuyenDuAn ToEntity()
        {
            return new QuyenDuAn()
            {
                Id = this.Id,
                DuAnId = this.DuAnId,
                QuyenId = this.QuyenId
            };
        }
    }
}
