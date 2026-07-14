using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IDangHocService
    {
        public IQueryable<DangHoc> GetDangHoc(string keywords);
        public Task<DangHoc> GetDangHocById(int id);
        public Task CreateDangHoc(DangHoc dangHoc);
        public Task UpdateDangHoc(DangHoc dangHoc);
        public Task DeleteDangHoc(int id);
    }
}