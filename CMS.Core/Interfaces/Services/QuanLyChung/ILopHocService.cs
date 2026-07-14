using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ILopHocService
    {
        public IQueryable<LopHoc> GetLopHoc(string keywords);
        public Task<LopHoc> GetLopHocById(int id);
        public Task CreateLopHoc(LopHoc lopHoc);
        public Task UpdateLopHoc(LopHoc lopHoc);
        public Task DeleteLopHoc(int id);
    }
}