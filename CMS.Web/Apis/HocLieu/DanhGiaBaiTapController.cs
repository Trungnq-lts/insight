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
    public class DanhGiaBaiTapController : BaseApiController
    {
        private readonly IDanhGiaBaiTapService _danhGiaBaiTapService;
        private readonly IUserService _userService;

        public DanhGiaBaiTapController(IDanhGiaBaiTapService danhGiaBaiTapService,
                                       IUserService userService)
        {
            _danhGiaBaiTapService = danhGiaBaiTapService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<DanhGiaBaiTapDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetDanhGiaBaiTap(
            int baiTapId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _danhGiaBaiTapService.GetDanhGiaBaiTap(baiTapId);
            var danhGiaBaiTap = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhGiaBaiTap.TotalCount;
            var result = new PagedResult<DanhGiaBaiTapDTO>(pagination, danhGiaBaiTap.Select(DanhGiaBaiTapDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(DanhGiaBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{baiTapId}/myrating"), Authorize]
        public async Task<IActionResult> GetDanhGiaBaiTapCuaToi(int baiTapId)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var danhGiaBaiTap = await _danhGiaBaiTapService.GetDanhGiaBaiTapCuaToi(baiTapId, hocVien.Id);
            var result = DanhGiaBaiTapDTO.FromEntity(danhGiaBaiTap);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DanhGiaBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateDanhGiaBaiTap(DanhGiaBaiTapDTO danhGiaBaiTapDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var danhGiaBaiTap = danhGiaBaiTapDTO.ToEntity();
            await _danhGiaBaiTapService.CreateDanhGiaBaiTap(danhGiaBaiTap, hocVien.Id);
            danhGiaBaiTap.BaiTap = null;
            return Ok(danhGiaBaiTap);
        }

        [ProducesResponseType(typeof(DanhGiaBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateDanhGiaBaiTap(int id, [FromBody] DanhGiaBaiTapDTO danhGiaBaiTapDTO)
        {
            var danhGiaBaiTap = danhGiaBaiTapDTO.ToEntity();
            await _danhGiaBaiTapService.UpdateDanhGiaBaiTap(danhGiaBaiTap);
            return Ok(danhGiaBaiTap);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteDanhGiaBaiTap(int id)
        {
            await _danhGiaBaiTapService.DeleteDanhGiaBaiTap(id);
            return Ok();
        }
    }
}