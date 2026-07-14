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
    public class DangHocController : BaseApiController
    {
        private readonly IDangHocService _dangHocService;

        public DangHocController(IDangHocService dangHocService)
        {
            _dangHocService = dangHocService;
        }

        [ProducesResponseType(typeof(PagedResult<DangHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDangHoc([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _dangHocService.GetDangHoc(keywords);
            var dangHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = dangHoc.TotalCount;
            var result = new PagedResult<DangHocDTO>(pagination, dangHoc.Select(DangHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(DangHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDangHocById(int id)
        {
            var dangHoc = await _dangHocService.GetDangHocById(id);
            var result = DangHocDTO.FromEntity(dangHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DangHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateDangHoc(DangHocDTO dangHocDTO)
        {
            var dangHoc = dangHocDTO.ToEntity();
            await _dangHocService.CreateDangHoc(dangHoc);
            return Ok(dangHoc);
        }

        [ProducesResponseType(typeof(DangHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateDangHoc(int id, [FromBody] DangHocDTO dangHocDTO)
        {
            var dangHoc = dangHocDTO.ToEntity();
            await _dangHocService.UpdateDangHoc(dangHoc);
            return Ok(dangHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteDangHoc(int id)
        {
            await _dangHocService.DeleteDangHoc(id);
            return Ok();
        }
    }
}