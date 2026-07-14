using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ILoaiHocLieuService
    {
        public IQueryable<LoaiHocLieu> GetLoaiHocLieu(string keywords, int? monchiTietMonIdId = null);
        public Task<LoaiHocLieu> GetLoaiHocLieuById(int id);
        public Task CreateLoaiHocLieu(LoaiHocLieu loaiHocLieu);
        public Task UpdateLoaiHocLieu(LoaiHocLieu loaiHocLieu);
        public Task DeleteLoaiHocLieu(int id);
    }
}