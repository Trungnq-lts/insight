using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IDanhGiaBaiTapService
    {
        public IQueryable<DanhGiaBaiTap> GetDanhGiaBaiTap(int baiTapId);
        public Task<DanhGiaBaiTap> GetDanhGiaBaiTapById(int id);
        public Task<DanhGiaBaiTap> GetDanhGiaBaiTapCuaToi(int baiTapId, int hocVienId);
        public Task CreateDanhGiaBaiTap(DanhGiaBaiTap danhGiaBaiTap, int hocVienId);
        public Task UpdateDanhGiaBaiTap(DanhGiaBaiTap danhGiaBaiTap);
        public Task DeleteDanhGiaBaiTap(int id);
        public Task DeleteDanhGiaBaiTapByHocVienId(int hocVienId);
    }
}