using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services
{
    public interface ITrangThaiService
    {
        IQueryable<TrangThai> GetTrangThai(string keywords = null);
        Task<TrangThai> GetTrangThaiById(int id);
        Task CreateTrangThai(TrangThai trangThai);
        Task UpdateTrangThai(TrangThai trangThai);
        Task DeleteTrangThai(int id);
    }
}
