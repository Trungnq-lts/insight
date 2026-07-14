using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface ILichSuChiTietCongViecService
    {
        public IQueryable<LichSuChiTietCongViec> GetLichSuChiTietCongViec(string keywords = null,
            int? trangThaiId = null,
            int? chiTietCongViecId = null,
            int? thanhVienDuAnId = null);
        public Task<LichSuChiTietCongViec> GetLichSuChiTietCongViecById(int id);
        public Task<ServiceResult> CreateLichSuChiTietCongViec(LichSuChiTietCongViec lichSuChiTietCongViec);
        public Task<ServiceResult> UpdateLichSuChiTietCongViec(LichSuChiTietCongViec lichSuChiTietCongViec);
        public Task<ServiceResult> DeleteLichSuChiTietCongViec(int id);
        public IQueryable<LichSuChiTietCongViec> GetLichSuChiTietCongViecByChiTietCongViecId(int id);
    }
}
