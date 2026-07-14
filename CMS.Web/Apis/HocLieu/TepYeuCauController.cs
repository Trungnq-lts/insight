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
    public class TepYeuCauController : BaseApiController
    {
        private readonly ITepYeuCauService _tepYeuCauService;

        public TepYeuCauController(ITepYeuCauService tepYeuCauService)
        {
            _tepYeuCauService = tepYeuCauService;
        }

        [ProducesResponseType(typeof(PagedResult<TepYeuCauDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetTepYeuCau([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _tepYeuCauService.GetTepYeuCau(keywords);
            var tepYeuCau = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tepYeuCau.TotalCount;
            var result = new PagedResult<TepYeuCauDTO>(pagination, tepYeuCau.Select(x => TepYeuCauDTO.FromEntity(x)));
            return Ok(result);
        }

        [ProducesResponseType(typeof(TepYeuCauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetTepYeuCauById(int id)
        {
            var tepYeuCau = await _tepYeuCauService.GetTepYeuCauById(id);
            var result = TepYeuCauDTO.FromEntity(tepYeuCau);
            return Ok(result);
        }

        [ProducesResponseType(typeof(TepYeuCauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateTepYeuCau(TepYeuCauDTO tepYeuCauDTO)
        {
            var tepYeuCau = tepYeuCauDTO.ToEntity();
            await _tepYeuCauService.CreateTepYeuCau(tepYeuCau);
            return Ok(tepYeuCau);
        }

        [ProducesResponseType(typeof(TepYeuCauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateTepYeuCau(int id, [FromBody] TepYeuCauDTO tepYeuCauDTO)
        {
            var tepYeuCau = tepYeuCauDTO.ToEntity();
            await _tepYeuCauService.UpdateTepYeuCau(tepYeuCau);
            return Ok(tepYeuCau);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTepYeuCau(int id)
        {
            await _tepYeuCauService.DeleteTepYeuCau(id);
            return Ok();
        }
    }
}