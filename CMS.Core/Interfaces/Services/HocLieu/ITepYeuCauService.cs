using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ITepYeuCauService
    {
        public IQueryable<TepYeuCau> GetTepYeuCau(string keywords);
        public Task<TepYeuCau> GetTepYeuCauById(int id);
        public Task CreateTepYeuCau(TepYeuCau tepYeuCau);
        public Task UpdateTepYeuCau(TepYeuCau tepYeuCau);
        public Task DeleteTepYeuCau(int id);
    }
}