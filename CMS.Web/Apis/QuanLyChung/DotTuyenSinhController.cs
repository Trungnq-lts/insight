using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class DotTuyenSinhController : BaseApiController
    {
        private readonly IDotTuyenSinhService _dotTuyenSinhService;

        public DotTuyenSinhController(IDotTuyenSinhService dotTuyenSinhService)
        {
            _dotTuyenSinhService = dotTuyenSinhService;
        }

        [ProducesResponseType(typeof(PagedResult<DotTuyenSinhDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDotTuyenSinh([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _dotTuyenSinhService.GetDotTuyenSinh(keywords);
            var dotTuyenSinh = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = dotTuyenSinh.TotalCount;
            var result = new PagedResult<DotTuyenSinhDTO>(pagination, dotTuyenSinh.Select(DotTuyenSinhDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(DotTuyenSinhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDotTuyenSinhById(int id)
        {
            var dotTuyenSinh = await _dotTuyenSinhService.GetDotTuyenSinhById(id);
            var result = DotTuyenSinhDTO.FromEntity(dotTuyenSinh);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DotTuyenSinhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateDotTuyenSinh(DotTuyenSinhDTO dotTuyenSinhDTO)
        {
            var dotTuyenSinh = dotTuyenSinhDTO.ToEntity();
            await _dotTuyenSinhService.CreateDotTuyenSinh(dotTuyenSinh);
            return Ok(dotTuyenSinh);
        }

        [ProducesResponseType(typeof(DotTuyenSinhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateDotTuyenSinh(int id, [FromBody] DotTuyenSinhDTO dotTuyenSinhDTO)
        {
            var dotTuyenSinh = dotTuyenSinhDTO.ToEntity();
            await _dotTuyenSinhService.UpdateDotTuyenSinh(dotTuyenSinh);
            return Ok(dotTuyenSinh);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteDotTuyenSinh(int id)
        {
            await _dotTuyenSinhService.DeleteDotTuyenSinh(id);
            return Ok();
        }
    }
}