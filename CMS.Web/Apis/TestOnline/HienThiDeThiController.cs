using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class HienThiDeThiController : BaseApiController
    {
        private readonly IHienThiDeThiService _hienThiDeThiService;

        public HienThiDeThiController(IHienThiDeThiService hienThiDeThiService)
        {
            _hienThiDeThiService = hienThiDeThiService;
        }

        //[ProducesResponseType(typeof(PagedResult<HienThiDeThiDTO>), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[HttpGet, Authorize]
        //public async Task<IActionResult> GetHienThiDeThi(
        //    [FromQuery] int cauHoiId,
        //    [FromQuery] Pagination pagination = null)
        //{
        //    var query = _hienThiDeThiService.GetHienThiDeThi(cauHoiId);
        //    var hienThiDeThi = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
        //    pagination.TotalItems = hienThiDeThi.TotalCount;
        //    var result = new PagedResult<HienThiDeThiDTO>(pagination, hienThiDeThi.Select(HienThiDeThiDTO.FromEntity));
        //    return Ok(result);
        //}

        //[ProducesResponseType(typeof(HienThiDeThiDTO), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        //public async Task<IActionResult> GetHienThiDeThiById(int id)
        //{
        //    var hienThiDeThi = await _hienThiDeThiService.GetHienThiDeThiById(id);
        //    var result = HienThiDeThiDTO.FromEntity(hienThiDeThi);
        //    return Ok(result);
        //}

        [ProducesResponseType(typeof(HienThiDeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateHienThiDeThi(HienThiDeThiDTO hienThiDeThiDTO)
        {
            var hienThiDeThi = hienThiDeThiDTO.ToEntity();
            await _hienThiDeThiService.CreateHienThiDeThi(hienThiDeThi);
            return Ok(hienThiDeThi);
        }
        //[ProducesResponseType(typeof(HienThiDeThiDTO), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[HttpPost("{deThiId}"), Authorize(Roles = Roles.ADMIN)]
        //public async Task<IActionResult> CreateDsHienThiDeThi(int[] khoaHocId, int deThiId)
        //{
        //    var lstHienThiDeThi = _hienThiDeThiService.CreateDsHienThiDeThi(khoaHocId, deThiId);

        //    var hienThiDeThi = hienThiDeThiDTO.ToEntity();
        //    await _hienThiDeThiService.CreateHienThiDeThi(hienThiDeThi);
        //    return Ok(hienThiDeThi);
        //}
        [ProducesResponseType(typeof(HienThiDeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateHienThiDeThi(int id, [FromBody] HienThiDeThiDTO hienThiDeThiDTO)
        {
            var hienThiDeThi = hienThiDeThiDTO.ToEntity();
            await _hienThiDeThiService.UpdateHienThiDeThi(hienThiDeThi);
            return Ok(hienThiDeThi);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteHienThiDeThi(int id)
        {
            await _hienThiDeThiService.DeleteHienThiDeThi(id);
            return Ok();
        }
    }
}