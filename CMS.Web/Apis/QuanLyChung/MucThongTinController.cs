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
    public class MucThongTinController : BaseApiController
    {
        private readonly IMucThongTinService _mucThongTinService;

        public MucThongTinController(IMucThongTinService mucThongTinService)
        {
            _mucThongTinService = mucThongTinService;
        }

        [ProducesResponseType(typeof(PagedResult<MucThongTinDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetMucThongTin([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _mucThongTinService.GetMucThongTin(keywords);
            var mucThongTin = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = mucThongTin.TotalCount;
            var result = new PagedResult<MucThongTinDTO>(pagination, mucThongTin.Select(MucThongTinDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(MucThongTinDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetMucThongTinById(int id)
        {
            var mucThongTin = await _mucThongTinService.GetMucThongTinById(id);
            var result = MucThongTinDTO.FromEntity(mucThongTin);
            return Ok(result);
        }

        [ProducesResponseType(typeof(MucThongTinDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateMucThongTin(MucThongTinDTO mucThongTinDTO)
        {
            var mucThongTin = mucThongTinDTO.ToEntity();
            await _mucThongTinService.CreateMucThongTin(mucThongTin);
            return Ok(mucThongTin);
        }

        [ProducesResponseType(typeof(MucThongTinDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateMucThongTin(int id, [FromBody] MucThongTinDTO mucThongTinDTO)
        {
            var mucThongTin = mucThongTinDTO.ToEntity();
            await _mucThongTinService.UpdateMucThongTin(mucThongTin);
            return Ok(mucThongTin);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteMucThongTin(int id)
        {
            await _mucThongTinService.DeleteMucThongTin(id);
            return Ok();
        }
    }
}