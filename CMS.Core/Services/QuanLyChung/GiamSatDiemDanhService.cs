using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Services
{
    public class GiamSatDiemDanhService : IGiamSatDiemDanhService
    {
        private readonly IRepository<GiamSatDiemDanh> _giamSatDiemDanhRepository;
        public GiamSatDiemDanhService(IRepository<GiamSatDiemDanh> giamSatDiemDanhRepository)
        {
            _giamSatDiemDanhRepository = giamSatDiemDanhRepository;
        }
        public IQueryable<GiamSatDiemDanh> GetGiamSatDiemDanh(string keywords)
        {
            var query = _giamSatDiemDanhRepository.TableUntracked;
            return query;
        }

        public async Task<GiamSatDiemDanh> GetGiamSatDiemDanhById(int id)
        {
            return await _giamSatDiemDanhRepository.GetByIdAsync(id);
        }
        public async Task CreateGiamSatDiemDanh(GiamSatDiemDanh giamSatDiemDanh)
        {
            await _giamSatDiemDanhRepository.AddAsync(giamSatDiemDanh);
        }
        public async Task UpdateGiamSatDiemDanh(GiamSatDiemDanh giamSatDiemDanh)
        {
            await _giamSatDiemDanhRepository.UpdateAsync(giamSatDiemDanh);
        }
        public async Task DeleteGiamSatDiemDanh(int id)
        {
            var giamSatDiemDanh = await _giamSatDiemDanhRepository.GetByIdAsync(id);
            await _giamSatDiemDanhRepository.DeleteAsync(giamSatDiemDanh);
        }
    }
}