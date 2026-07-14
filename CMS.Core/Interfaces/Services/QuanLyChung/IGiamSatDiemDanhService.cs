using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IGiamSatDiemDanhService
    {
        public IQueryable<GiamSatDiemDanh> GetGiamSatDiemDanh(string keywords);
        public Task<GiamSatDiemDanh> GetGiamSatDiemDanhById(int id);
        public Task CreateGiamSatDiemDanh(GiamSatDiemDanh giamSatDiemDanh);
        public Task UpdateGiamSatDiemDanh(GiamSatDiemDanh giamSatDiemDanh);
        public Task DeleteGiamSatDiemDanh(int id);
    }
}