using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface ITestCaseService
    {
        IQueryable<TestCase> GetTestCase(string keywords = null);
        Task<TestCase> GetTestCaseById(int id);
        Task CreateTestCase(TestCase TestCase);
        Task UpdateTestCase(TestCase TestCase);
        Task DeleteTestCase(int id);
    }
}
