using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface ILoaiCongViecService
    {
        public IQueryable<LoaiCongViec> GetLoaiCongViec(string keywords);
        public Task<LoaiCongViec> GetLoaiCongViecById(int id);
        public Task<ServiceResult> CreateLoaiCongViec(LoaiCongViec loaiCongViec);
        public Task UpdateLoaiCongviec(LoaiCongViec loaiCongViec);
        public Task<ServiceResult> DeleteLoaiCongViec(int id);
    }
}
