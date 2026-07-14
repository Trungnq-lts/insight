using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IDotTuyenSinhService
    {
        public IQueryable<DotTuyenSinh> GetDotTuyenSinh(string keywords);
        public Task<DotTuyenSinh> GetDotTuyenSinhById(int id);
        public Task CreateDotTuyenSinh(DotTuyenSinh dotTuyenSinh);
        public Task UpdateDotTuyenSinh(DotTuyenSinh dotTuyenSinh);
        public Task DeleteDotTuyenSinh(int id);
    }
}