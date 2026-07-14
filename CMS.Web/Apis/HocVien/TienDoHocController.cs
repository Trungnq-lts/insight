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
    public class TienDoHocController : BaseApiController
    {
        private readonly ITienDoHocService _tienDoHocService;

        public TienDoHocController(ITienDoHocService tienDoHocService)
        {
            _tienDoHocService = tienDoHocService;
        }

        [ProducesResponseType(typeof(PagedResult<TienDoHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetTienDoHoc([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _tienDoHocService.GetTienDoHoc(keywords);
            var tienDoHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tienDoHoc.TotalCount;
            var result = new PagedResult<TienDoHocDTO>(pagination, tienDoHoc.Select(TienDoHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(TienDoHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetTienDoHocById(int id)
        {
            var tienDoHoc = await _tienDoHocService.GetTienDoHocById(id);
            var result = TienDoHocDTO.FromEntity(tienDoHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(TienDoHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateTienDoHoc(TienDoHocDTO tienDoHocDTO)
        {
            var tienDoHoc = tienDoHocDTO.ToEntity();
            await _tienDoHocService.CreateTienDoHoc(tienDoHoc);
            return Ok(tienDoHoc);
        }

        [ProducesResponseType(typeof(TienDoHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateTienDoHoc(int id, [FromBody] TienDoHocDTO tienDoHocDTO)
        {
            var tienDoHoc = tienDoHocDTO.ToEntity();
            await _tienDoHocService.UpdateTienDoHoc(tienDoHoc);
            return Ok(tienDoHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTienDoHoc(int id)
        {
            await _tienDoHocService.DeleteTienDoHoc(id);
            return Ok();
        }
    }
}