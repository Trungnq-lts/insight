using CMS.Core.Entities.TaskManagement;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IBaoCaoService
    {
        public IQueryable<BaoCao> GetBaoCaoByChiTietCongViecId(int chiTietCongViecId);
        public Task CreateBaoCao(BaoCao baoCao, int hocVienId);
    }
}
