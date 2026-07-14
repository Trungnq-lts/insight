using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class LichSuTruyCapController : BaseApiController
    {
        private readonly ILichSuTruyCapService _lichSuTruyCapService;
        private readonly IUserService _userService;

        public LichSuTruyCapController(ILichSuTruyCapService lichSuTruyCapService,
                                       IUserService userService)
        {
            _lichSuTruyCapService = lichSuTruyCapService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<LichSuTruyCapDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLichSuTruyCap([FromQuery] string keywords = null,
                                                          [FromQuery] int? hocVienId = null,
                                                          [FromQuery] DateTime? ngay = null,
                                                          [FromQuery] Pagination pagination = null)
        {
            var query = _lichSuTruyCapService.GetLichSuTruyCap(keywords, hocVienId, ngay);
            var lichSuTruyCap = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lichSuTruyCap.TotalCount;
            var result = new PagedResult<LichSuTruyCapDTO>(pagination, lichSuTruyCap.Select(LichSuTruyCapDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(LichSuTruyCapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLichSuTruyCapById(int id)
        {
            var lichSuTruyCap = await _lichSuTruyCapService.GetLichSuTruyCapById(id);
            var result = LichSuTruyCapDTO.FromEntity(lichSuTruyCap);
            return Ok(result);
        }

        [ProducesResponseType(typeof(LichSuTruyCapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateLichSuTruyCap(LichSuTruyCapDTO lichSuTruyCapDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null)
                return Unauthorized();
            var lichSuTruyCap = lichSuTruyCapDTO.ToEntity();
            lichSuTruyCap.HocVienId = hocVien.Id;
            var res = await _lichSuTruyCapService.CreateLichSuTruyCap(lichSuTruyCap);
            return Ok(res);
        }

        [ProducesResponseType(typeof(LichSuTruyCapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateLichSuTruyCap(int id, [FromBody] LichSuTruyCapDTO lichSuTruyCapDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null)
                return Unauthorized();
            var lichSuTruyCap = lichSuTruyCapDTO.ToEntity();
            var res = await _lichSuTruyCapService.UpdateLichSuTruyCap(lichSuTruyCap);
            return Ok(res);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteLichSuTruyCap(int id)
        {
            await _lichSuTruyCapService.DeleteLichSuTruyCap(id);
            return Ok();
        }
    }
}