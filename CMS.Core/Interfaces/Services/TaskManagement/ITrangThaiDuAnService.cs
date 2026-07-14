using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface ITrangThaiDuAnService
    {
        IQueryable<TrangThaiDuAn> GetTrangThaiDuAnByDuAnId(int duAnId, string tenCongViec = null, int? loaiCongViecId = null);
        Task<ServiceResult> CreateTrangThaiDuAn(TrangThaiDuAn trangThaiDuAn);
        Task<ServiceResult> UpdateTrangThaiDuAn(TrangThaiDuAn trangThaiDuAn);
        Task DeleteTrangThaiDuAn(int id);
    }
}
