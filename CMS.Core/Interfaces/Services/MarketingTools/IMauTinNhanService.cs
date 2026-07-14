using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IMauTinNhanService
    {
        public IQueryable<MauTinNhan> GetMauTinNhan(string keywords);
        public Task<MauTinNhan> GetMauTinNhanById(int id);
        public Task CreateMauTinNhan(MauTinNhan mauTinNhan, int creatorId);
        public Task UpdateMauTinNhan(MauTinNhan mauTinNhan, int updaterId);
        public Task DeleteMauTinNhan(int id);
        public Task DeleteMauTinNhanByHocVienId(int hocVienId);
    }
}