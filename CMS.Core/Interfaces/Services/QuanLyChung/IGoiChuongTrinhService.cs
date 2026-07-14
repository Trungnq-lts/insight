using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IGoiChuongTrinhService
    {
        public IQueryable<GoiChuongTrinh> GetGoiChuongTrinh(string keywords);
        public Task<GoiChuongTrinh> GetGoiChuongTrinhById(int id);
        public Task CreateGoiChuongTrinh(GoiChuongTrinh goiChuongTrinh);
        public Task UpdateGoiChuongTrinh(GoiChuongTrinh goiChuongTrinh);
        public Task DeleteGoiChuongTrinh(int id);
    }
}