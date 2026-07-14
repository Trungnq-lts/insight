using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ITrungTamService
    {
        public IQueryable<TrungTam> GetTrungTam(string keywords);
        public Task<TrungTam> GetTrungTamById(int id);
        public Task CreateTrungTam(TrungTam trungTam);
        public Task UpdateTrungTam(TrungTam trungTam);
        public Task DeleteTrungTam(int id);
        public Task<int> CountTotalHocVien(int trungTamId);
    }
}