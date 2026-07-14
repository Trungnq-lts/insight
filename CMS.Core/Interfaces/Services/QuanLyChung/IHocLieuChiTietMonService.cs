using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IHocLieuChiTietMonService
    {
        public IQueryable<HocLieuChiTietMon> GetHocLieuChiTietMon(string keywords, int? chiTietMonId = null);
        public Task<HocLieuChiTietMon> GetHocLieuChiTietMonById(int id);
        public Task CreateHocLieuChiTietMon(HocLieuChiTietMon hocLieuChiTietMon);
        public Task UpdateHocLieuChiTietMon(HocLieuChiTietMon hocLieuChiTietMon);
        public Task DeleteHocLieuChiTietMon(int id);
    }
}