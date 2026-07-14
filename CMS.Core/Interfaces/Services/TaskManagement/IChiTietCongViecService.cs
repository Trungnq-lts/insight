using CMS.Core.Entities.TaskManagement;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IChiTietCongViecService
    {
        Task<int> GetSoLuongChiTietCongViecByCongViecId(int congViecId);
        Task<int> GetSoLuongChiTietCongViecByCongViecIdAndTrangThaiId(int congViecId, int trangThaiId);
        public IQueryable<ChiTietCongViec> GetChiTietCongViecByCongViecId(int congViecId);
        Task CreateChiTietCongViec(ChiTietCongViec chiTietCongViec, int hocVienId);
        Task UpdateChiTietCongViec(ChiTietCongViec chiTietCongViec, int hocVienId);
        Task DeleteChiTietCongViec(int id);
    }
}
