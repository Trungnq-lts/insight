using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IChiTietTepLamService
    {
        public IQueryable<ChiTietTepLam> GetChiTietTepLam(string keywords);
        public Task<ChiTietTepLam> GetChiTietTepLamById(int id);
        public Task CreateChiTietTepLam(ChiTietTepLam chiTietTepLam);
        public Task UpdateChiTietTepLam(ChiTietTepLam chiTietTepLam);
        public Task DeleteChiTietTepLam(int id);
    }
}