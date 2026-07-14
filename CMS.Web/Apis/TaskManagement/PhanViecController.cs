using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using CMS.Web.ApiModels.TaskManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis.TaskManagement
{
    public class PhanViecController : BaseApiController
    {
        private readonly IPhanViecService _phanViecService;
        private readonly IUserService _userService;

        public PhanViecController(IPhanViecService phanViecService, IUserService userService)
        {
            _phanViecService = phanViecService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<PhanViecDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetPhanViec(
            [FromQuery] int congViecId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _phanViecService.GetPhanViecByCongViecId(congViecId);
            var phanViec = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = phanViec.TotalCount;
            var result = new PagedResult<PhanViecDTO>(pagination, phanViec.Select(PhanViecDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(PhanViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> CreatePhanViec(PhanViecDTO phanViecDTO)
        {
            phanViecDTO.NgayPhanViec = DateTime.Now;
            var phanViec = phanViecDTO.ToEntity();
            var seviceResult = await _phanViecService.CreatePhanViec(phanViec);
            if (!seviceResult.Succeeded)
                return BadRequest(seviceResult.Errors);
            return Ok(phanViecDTO);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeletePhanViec(int id)
        {
            await _phanViecService.DeletePhanViec(id);
            return Ok();
        }
        [ProducesResponseType(typeof(PagedResult<PhanViecDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("user"), Authorize]
        public async Task<IActionResult> GetPhanViecByHocVienAndCongViec(
            [FromQuery] int congViecId,
            [FromQuery] Pagination pagination = null)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var query = _phanViecService.GetPhanViecByHocVienAndCongViec(hocVien.Id, congViecId);
            var phanViec = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = phanViec.TotalCount;
            var result = new PagedResult<PhanViecDTO>(pagination, phanViec.Select(PhanViecDTO.FromEntity));
            return Ok(result);
        }
    }
}
