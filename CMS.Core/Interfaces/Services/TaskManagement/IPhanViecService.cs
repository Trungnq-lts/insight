using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IPhanViecService
    {
        IQueryable<PhanViec> GetPhanViecByCongViecId(int congViecId);
        public Task<ServiceResult> CreatePhanViec(PhanViec phanViec);
        public Task DeletePhanViec(int phanViecId);
        IQueryable<PhanViec> GetPhanViecByHocVienAndCongViec(int hocVienId, int congViecId);
    }
}
