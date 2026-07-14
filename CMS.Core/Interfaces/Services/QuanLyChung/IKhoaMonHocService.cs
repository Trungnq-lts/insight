using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IKhoaMonHocService
    {
        public IQueryable<KhoaMonHoc> GetKhoaMonHoc(string keywords, int? khoaHocId = null);
        public Task<KhoaMonHoc> GetKhoaMonHocById(int id);
        public Task CreateKhoaMonHoc(KhoaMonHoc khoaMonHoc);
        public Task UpdateKhoaMonHoc(KhoaMonHoc khoaMonHoc);
        public Task DeleteKhoaMonHoc(int id);
    }
}