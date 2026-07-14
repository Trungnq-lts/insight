using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ILichHocService
    {
        public IQueryable<LichHoc> GetLichHoc(string keywords = null, int? hocVienId = null);
        public Task<LichHoc> GetLichHocById(int id);
        public Task CreateLichHoc(LichHoc lichHoc);
        public Task UpdateLichHoc(LichHoc lichHoc);
        public Task DeleteLichHoc(int id);
    }
}