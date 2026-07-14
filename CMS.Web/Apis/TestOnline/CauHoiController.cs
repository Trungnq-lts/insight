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
    public class CauHoiController : BaseApiController
    {
        private readonly ICauHoiService _cauHoiService;

        public CauHoiController(ICauHoiService cauHoiService)
        {
            _cauHoiService = cauHoiService;
        }

        [ProducesResponseType(typeof(PagedResult<CauHoiDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetCauHoi(
            [FromQuery] string keywords = null,
            [FromQuery] int? dangCauHoiId = null,
            [FromQuery] int? khoCauHoiId = null,
            [FromQuery] int? mucDoId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _cauHoiService.GetCauHoi(keywords, dangCauHoiId, khoCauHoiId, mucDoId);
            var cauHoi = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = cauHoi.TotalCount;
            var result = new PagedResult<CauHoiDTO>(pagination, cauHoi.Select(CauHoiDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("goiykyhieu/{khoCauHoiId}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetSuggestKyHieu(int khoCauHoiId)
        {
            var result = await _cauHoiService.GetSuggestKyHieu(khoCauHoiId);
            return Ok(new { kyHieu = result });
        }

        [ProducesResponseType(typeof(CauHoiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetCauHoiById(int id)
        {
            var cauHoi = await _cauHoiService.GetCauHoiById(id);
            var result = CauHoiDTO.FromEntity(cauHoi);
            return Ok(result);
        }

        [ProducesResponseType(typeof(CauHoiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> CreateCauHoi(CauHoiDTO cauHoiDTO)
        {
            var cauHoi = cauHoiDTO.ToEntity();
            var serviceResult = await _cauHoiService.CreateCauHoi(cauHoi);
            if (!serviceResult.Succeeded)
                return BadRequest(serviceResult.Errors);
            return Ok(cauHoi);
        }

        [ProducesResponseType(typeof(CauHoiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> UpdateCauHoi(int id, [FromBody] CauHoiDTO cauHoiDTO)
        {
            var cauHoi = cauHoiDTO.ToEntity();
            await _cauHoiService.UpdateCauHoi(cauHoi);
            cauHoi.DapAnCauHoi = null;
            cauHoi.DangCauHoi = null;
            return Ok(cauHoi);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> DeleteCauHoi(int id)
        {
            await _cauHoiService.DeleteCauHoi(id);
            return Ok();
        }
    }
}