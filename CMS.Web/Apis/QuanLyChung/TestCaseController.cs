using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Infrastructure;
using CMS.Web.ApiModels.QuanLyChung;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

namespace CMS.Web.Apis.QuanLyChung
{
    public class TestCaseController : BaseApiController
    {
        private readonly ITestCaseService _service;
        public TestCaseController(ITestCaseService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<TestCaseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetTestCase([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _service.GetTestCase(keywords);
            var TestCase = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = TestCase.TotalCount;
            var result = new PagedResult<TestCaseDTO>(pagination, TestCase.Select(TestCaseDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(TestCaseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetTestCaseById(int id)
        {
            var TestCase = await _service.GetTestCaseById(id);
            var result = TestCaseDTO.FromEntity(TestCase);
            return Ok(result);
        }
        [ProducesResponseType(typeof(TestCaseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateTestCase(TestCaseDTO TestCaseDTO)
        {
            var TestCase = TestCaseDTO.ToEntity();
            await _service.CreateTestCase(TestCase);
            return Ok(TestCase);
        }

        [ProducesResponseType(typeof(TestCaseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateTestCase(int id, [FromBody] TestCaseDTO TestCaseDTO)
        {
            var TestCase = TestCaseDTO.ToEntity();
            await _service.UpdateTestCase(TestCase);
            return Ok(TestCase);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTestCase(int id)
        {
            await _service.DeleteTestCase(id);
            return Ok();
        }
    }
}
