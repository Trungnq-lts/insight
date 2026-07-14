using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IMucThongTinService
    {
        public IQueryable<MucThongTin> GetMucThongTin(string keywords);
        public Task<MucThongTin> GetMucThongTinById(int id);
        public Task CreateMucThongTin(MucThongTin mucThongTin);
        public Task UpdateMucThongTin(MucThongTin mucThongTin);
        public Task DeleteMucThongTin(int id);
    }
}