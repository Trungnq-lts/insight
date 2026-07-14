using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.QuanLyChung;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class TestCaseService : ITestCaseService
    {
        private readonly IRepository<TestCase> _TestCaseRepository;
        public TestCaseService(IRepository<TestCase> TestCaseRepository)
        {
            _TestCaseRepository = TestCaseRepository;
        }
        public IQueryable<TestCase> GetTestCase(string keywords = null)
        {
            var query = _TestCaseRepository.TableUntracked
               .Where(x => true);
            if (keywords.HasValue())
            {
                query = query
                  .Where(TestCase =>
                      true
                  );
            }
            return query;
        }
        public async Task<TestCase> GetTestCaseById(int id)
        {
            return await _TestCaseRepository.GetByIdAsync(id);
        }
        public async Task CreateTestCase(TestCase TestCase)
        {
            await _TestCaseRepository.AddAsync(TestCase);
        }
        public async Task UpdateTestCase(TestCase TestCase)
        {
            await _TestCaseRepository.UpdateAsync(TestCase);
        }
        public async Task DeleteTestCase(int id)
        {
            var TestCase = await _TestCaseRepository.GetByIdAsync(id);
            await _TestCaseRepository.DeleteAsync(TestCase);
        }
    }
}
