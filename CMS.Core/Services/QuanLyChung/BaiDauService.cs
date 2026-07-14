using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class BaiDauService : IBaiDauService
    {
        private readonly IRepository<BaiDau> _baiDauRepository;
        private readonly IRepository<TestCase> _testCaseRepository;
        public BaiDauService(IRepository<BaiDau> baiDauRepository,
                               IRepository<TestCase> testCaseRepository)
        {
            _baiDauRepository = baiDauRepository;
            _testCaseRepository = testCaseRepository;
        }
        public IQueryable<BaiDau> GetBaiDau(string keywords)
        {
            var query = _baiDauRepository.TableUntracked
                .Include(c => c.TestCase)
                .Include(c => c.CodeMau)
                .Where(c => true);

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(BaiDau =>
                        BaiDau.TieuDe.ToLower().Contains(keywords)
                    );
            }
            return query;
        }

        public async Task<BaiDau> GetBaiDauById(int id)
        {
            return await _baiDauRepository.TableUntracked.Include(c => c.TestCase)
                .Include(c => c.CodeMau).FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task CreateBaiDau(BaiDau BaiDau)
        {
            await _baiDauRepository.AddAsync(BaiDau);
        }
        public async Task UpdateBaiDau(BaiDau BaiDau)
        {
            await _baiDauRepository.UpdateAsync(BaiDau);
        }
        public async Task DeleteBaiDau(int id)
        {
            var BaiDau = await _baiDauRepository.GetByIdAsync(id);
            await _baiDauRepository.DeleteAsync(BaiDau);
        }
    }
}