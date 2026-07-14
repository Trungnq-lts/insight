using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IThanhVienDuAnService
    {
        public IQueryable<ThanhVienDuAn> GetThanhVienDuAnByDuAnId(int duAnId);
        public IQueryable<ThanhVienDuAn> GetThanhVienDuAnByDuAnIdAndHocVienId(int duAnId, int hocVienId);
        public Task<ServiceResult> CreateThanhVienDuAn(ThanhVienDuAn thanhVienDuAn);
        public Task<ServiceResult> UpdateThanhVienDuAn(ThanhVienDuAn thanhVienDuAn);
        public Task<ServiceResult> DeleteThanhVienDuAn(int id);
        public Task DeleteThanhVienDuAnByHocVienId(int hocVienId);
    }
}
