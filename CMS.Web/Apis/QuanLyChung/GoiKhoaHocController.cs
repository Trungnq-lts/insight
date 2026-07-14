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
    public class GoiKhoaHocController : BaseApiController
    {
        private readonly IGoiKhoaHocService _goiKhoaHocService;

        public GoiKhoaHocController(IGoiKhoaHocService goiKhoaHocService)
        {
            _goiKhoaHocService = goiKhoaHocService;
        }

        [ProducesResponseType(typeof(PagedResult<GoiKhoaHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetGoiKhoaHoc(
            [FromQuery] int khoaHocId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _goiKhoaHocService.GetGoiKhoaHoc(khoaHocId);
            var goiKhoaHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = goiKhoaHoc.TotalCount;
            var result = new PagedResult<GoiKhoaHocDTO>(pagination, goiKhoaHoc.Select(GoiKhoaHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(GoiKhoaHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGoiKhoaHocById(int id)
        {
            var goiKhoaHoc = await _goiKhoaHocService.GetGoiKhoaHocById(id);
            var result = GoiKhoaHocDTO.FromEntity(goiKhoaHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(GoiKhoaHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateGoiKhoaHoc(GoiKhoaHocDTO goiKhoaHocDTO)
        {
            var goiKhoaHoc = goiKhoaHocDTO.ToEntity();
            await _goiKhoaHocService.CreateGoiKhoaHoc(goiKhoaHoc);
            return Ok(goiKhoaHoc);
        }

        [ProducesResponseType(typeof(GoiKhoaHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateGoiKhoaHoc(int id, [FromBody] GoiKhoaHocDTO goiKhoaHocDTO)
        {
            var goiKhoaHoc = goiKhoaHocDTO.ToEntity();
            await _goiKhoaHocService.UpdateGoiKhoaHoc(goiKhoaHoc);
            return Ok(goiKhoaHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteGoiKhoaHoc(int id)
        {
            await _goiKhoaHocService.DeleteGoiKhoaHoc(id);
            return Ok();
        }
    }
}