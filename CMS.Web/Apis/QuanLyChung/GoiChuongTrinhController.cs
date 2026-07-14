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
    public class GoiChuongTrinhController : BaseApiController
    {
        private readonly IGoiChuongTrinhService _goiChuongTrinhService;

        public GoiChuongTrinhController(IGoiChuongTrinhService goiChuongTrinhService)
        {
            _goiChuongTrinhService = goiChuongTrinhService;
        }

        [ProducesResponseType(typeof(PagedResult<GoiChuongTrinhDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetGoiChuongTrinh([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _goiChuongTrinhService.GetGoiChuongTrinh(keywords);
            var goiChuongTrinh = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = goiChuongTrinh.TotalCount;
            var result = new PagedResult<GoiChuongTrinhDTO>(pagination, goiChuongTrinh.Select(GoiChuongTrinhDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(GoiChuongTrinhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGoiChuongTrinhById(int id)
        {
            var goiChuongTrinh = await _goiChuongTrinhService.GetGoiChuongTrinhById(id);
            var result = GoiChuongTrinhDTO.FromEntity(goiChuongTrinh);
            return Ok(result);
        }

        [ProducesResponseType(typeof(GoiChuongTrinhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateGoiChuongTrinh(GoiChuongTrinhDTO goiChuongTrinhDTO)
        {
            var goiChuongTrinh = goiChuongTrinhDTO.ToEntity();
            await _goiChuongTrinhService.CreateGoiChuongTrinh(goiChuongTrinh);
            return Ok(goiChuongTrinh);
        }

        [ProducesResponseType(typeof(GoiChuongTrinhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateGoiChuongTrinh(int id, [FromBody] GoiChuongTrinhDTO goiChuongTrinhDTO)
        {
            var goiChuongTrinh = goiChuongTrinhDTO.ToEntity();
            await _goiChuongTrinhService.UpdateGoiChuongTrinh(goiChuongTrinh);
            return Ok(goiChuongTrinh);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteGoiChuongTrinh(int id)
        {
            await _goiChuongTrinhService.DeleteGoiChuongTrinh(id);
            return Ok();
        }
    }
}