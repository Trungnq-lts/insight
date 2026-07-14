using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IQuyenService
    {
        public IQueryable<Quyen> GetQuyen(string keywords);
        public Task<Quyen> GetQuyenById(int id);
        public Task<ServiceResult> CreateQuyen(Quyen quyen);
        public Task UpdateQuyen(Quyen quyen);
        public Task<ServiceResult> DeleteQuyen(int id);
    }
}
