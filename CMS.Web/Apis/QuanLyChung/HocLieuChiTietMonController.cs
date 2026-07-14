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
    public class HocLieuChiTietMonController : BaseApiController
    {
        private readonly IHocLieuChiTietMonService _hocLieuChiTietMonService;

        public HocLieuChiTietMonController(IHocLieuChiTietMonService hocLieuChiTietMonService)
        {
            _hocLieuChiTietMonService = hocLieuChiTietMonService;
        }

        [ProducesResponseType(typeof(PagedResult<HocLieuChiTietMonDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetHocLieuChiTietMon([FromQuery] string keywords = null, [FromQuery] int? chiTietMonHocId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _hocLieuChiTietMonService.GetHocLieuChiTietMon(keywords, chiTietMonHocId);
            var hocLieuChiTietMon = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = hocLieuChiTietMon.TotalCount;
            var result = new PagedResult<HocLieuChiTietMonDTO>(pagination, hocLieuChiTietMon.Select(HocLieuChiTietMonDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(HocLieuChiTietMonDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetHocLieuChiTietMonById(int id)
        {
            var hocLieuChiTietMon = await _hocLieuChiTietMonService.GetHocLieuChiTietMonById(id);
            var result = HocLieuChiTietMonDTO.FromEntity(hocLieuChiTietMon);
            return Ok(result);
        }

        [ProducesResponseType(typeof(HocLieuChiTietMonDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateHocLieuChiTietMon(HocLieuChiTietMonDTO hocLieuChiTietMonDTO)
        {
            var hocLieuChiTietMon = hocLieuChiTietMonDTO.ToEntity();
            await _hocLieuChiTietMonService.CreateHocLieuChiTietMon(hocLieuChiTietMon);
            return Ok(hocLieuChiTietMon);
        }

        [ProducesResponseType(typeof(HocLieuChiTietMonDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateHocLieuChiTietMon(int id, [FromBody] HocLieuChiTietMonDTO hocLieuChiTietMonDTO)
        {
            var hocLieuChiTietMon = hocLieuChiTietMonDTO.ToEntity();
            await _hocLieuChiTietMonService.UpdateHocLieuChiTietMon(hocLieuChiTietMon);
            return Ok(hocLieuChiTietMon);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteHocLieuChiTietMon(int id)
        {
            await _hocLieuChiTietMonService.DeleteHocLieuChiTietMon(id);
            return Ok();
        }
    }
}