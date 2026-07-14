using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IGoiKhoaHocService
    {
        public IQueryable<GoiKhoaHoc> GetGoiKhoaHoc(int khoaHocId);
        public Task<GoiKhoaHoc> GetGoiKhoaHocById(int id);
        public Task CreateGoiKhoaHoc(GoiKhoaHoc goiKhoaHoc);
        public Task UpdateGoiKhoaHoc(GoiKhoaHoc goiKhoaHoc);
        public Task DeleteGoiKhoaHoc(int id);
    }
}