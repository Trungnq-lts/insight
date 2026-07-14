using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Core.Services.QuanLyChung;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CMS.Web.Apis.QuanLyChung
{
    public class CapDoBaiDauController : BaseApiController
    {
        private readonly ICapDoBaiDauService _capDoBaiDauService;
        public CapDoBaiDauController(ICapDoBaiDauService capDoBaiDauService)
        {
            _capDoBaiDauService = capDoBaiDauService;
        }

        [ProducesResponseType(typeof(CapDoBaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public IActionResult GetCapDoBaiDau([FromQuery] string? keywords = null, [FromQuery] Pagination pagination = null)
        {
            var query = _capDoBaiDauService.GetCapDoBaiDau(keywords);
            var capDoBaiDau = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalPages = capDoBaiDau.TotalCount;
            var result = new PagedResult<CapDoBaiDauDTO>(pagination, capDoBaiDau.Select(CapDoBaiDauDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(CapDoBaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetCapDoBaiDauById(int id)
        {
            var capDoBaiDau = await _capDoBaiDauService.GetCapDoBaiDauById(id);
            var result = CapDoBaiDauDTO.FromEntity(capDoBaiDau);
            return Ok(result);
        }

        [ProducesResponseType(typeof(CapDoBaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType (StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateCapDoBaiDau(CapDoBaiDauDTO capDoBaiDauDTO)
        {
            var capDoBaiDau = capDoBaiDauDTO.ToEntity();
            await _capDoBaiDauService.CreateCapDoBaiDau(capDoBaiDau);
            return Ok(capDoBaiDau);
        }

        [ProducesResponseType(typeof(CapDoBaiDauDTO),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"),  Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateCapDoBaiDau(int id, [FromBody] CapDoBaiDauDTO capDoBaiDauDTO)
        {
            var capDoBaiDau = capDoBaiDauDTO.ToEntity();
            await _capDoBaiDauService.UpdateCapDoBaiDau(capDoBaiDau);
            return Ok(capDoBaiDau);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteCapDoBaiDau(int id)
        {
            await _capDoBaiDauService.DeleteCapDoBaiDau(id);
            return Ok();
        }
    }
}
