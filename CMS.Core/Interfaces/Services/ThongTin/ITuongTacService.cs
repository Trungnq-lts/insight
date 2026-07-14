using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services
{
    public interface ITuongTacService
    {
        public IQueryable<TuongTac> GetTuongTacByThongTinId(int thongTinId);
        public Task<TuongTac> GetTuongTacById(int id);
        public Task<TuongTac> CreateTuongTac(TuongTac tuongTac, int? hocVienId = null);
        public Task UpdateTuongTac(TuongTac tuongTac);
        public Task DeleteTuongTac(int id);
    }
}
