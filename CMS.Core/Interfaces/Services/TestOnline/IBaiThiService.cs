using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TestOnline
{
    public interface IBaiThiService
    {
        public IQueryable<BaiThi> GetBaiThi(string keywords, int deThiId);
        public Task ScanBaiThi(int deThiId);
        public Task DeleteBaiThi(int id);
        public Task DeleteAllBaiThiByAccount(string account);
    }
}
