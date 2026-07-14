using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IQuyenDuAnService
    {
        public IQueryable<QuyenDuAn> GetQuyenDuAnByDuAnId(int duAnId);
        public Task<QuyenDuAn> GetQuyenDuAnById(int id);
        public Task<ServiceResult> CreateQuyenDuAn(QuyenDuAn quyenDuAn);
        public Task<ServiceResult> UpdateQuyenDuAn(QuyenDuAn quyenDuAn);
        public Task<ServiceResult> DeleteQuyenDuAn(int id);
    }
}
