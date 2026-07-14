using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ITienDoHocService
    {
        public IQueryable<TienDoHoc> GetTienDoHoc(string keywords);
        public Task<TienDoHoc> GetTienDoHocById(int id);
        public Task CreateTienDoHoc(TienDoHoc tienDoHoc);
        public Task UpdateTienDoHoc(TienDoHoc tienDoHoc);
        public Task DeleteTienDoHoc(int id);
    }
}