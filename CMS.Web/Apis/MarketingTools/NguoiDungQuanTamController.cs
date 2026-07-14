using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Web.ApiModels;
using CMS.Web.ApiModels.TaskManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class NguoiDungQuanTamController : BaseApiController
    {
        private readonly INguoiDungQuanTamService _nguoiDungQuanTamService;
        private readonly CMS.Core.Interfaces.Services.IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        public NguoiDungQuanTamController(INguoiDungQuanTamService nguoiDungQuanTamService,
                                          CMS.Core.Interfaces.Services.IUserService userService,
                                          UserManager<ApplicationUser> userManager)
        {
            _nguoiDungQuanTamService = nguoiDungQuanTamService;
            _userService = userService;
            _userManager = userManager;
        }

        [ProducesResponseType(typeof(PagedResult<NguoiDungQuanTamDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> GetNguoiDungQuanTam(
            [FromQuery] string keywords = null,
            [FromQuery] int? creatorId = null,
            [FromQuery] int? trangThaiHienTai = null,
            [FromQuery] DateTime? ngayCapNhatTrangThai = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _nguoiDungQuanTamService.GetNguoiDungQuanTam(keywords, creatorId, trangThaiHienTai, ngayCapNhatTrangThai);
            var nguoiDungQuanTam = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = nguoiDungQuanTam.TotalCount;
            var result = new PagedResult<NguoiDungQuanTamDTO>(pagination, nguoiDungQuanTam.Select(NguoiDungQuanTamDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(NguoiDungQuanTamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> GetNguoiDungQuanTamById(int id)
        {
            var nguoiDungQuanTam = await _nguoiDungQuanTamService.GetNguoiDungQuanTamById(id);
            var result = NguoiDungQuanTamDTO.FromEntity(nguoiDungQuanTam);
            return Ok(result);
        }

        [ProducesResponseType(typeof(NguoiDungQuanTamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> CreateNguoiDungQuanTam(NguoiDungQuanTamDTO nguoiDungQuanTamDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var nguoiDungQuanTam = nguoiDungQuanTamDTO.ToEntity();
            var res = await _nguoiDungQuanTamService.CreateNguoiDungQuanTam(nguoiDungQuanTam, hocVien.Id);
            if (!res.Succeeded) return BadRequest(res.Errors);
            return Ok(nguoiDungQuanTam);
        }

        [ProducesResponseType(typeof(NguoiDungQuanTamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> UpdateNguoiDungQuanTam(int id, [FromBody] NguoiDungQuanTamDTO nguoiDungQuanTamDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var nguoiDungQuanTam = nguoiDungQuanTamDTO.ToEntity();
            await _nguoiDungQuanTamService.UpdateNguoiDungQuanTam(nguoiDungQuanTam, hocVien.Id);
            return Ok(nguoiDungQuanTam);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> DeleteNguoiDungQuanTam(int id)
        {
            await _nguoiDungQuanTamService.DeleteNguoiDungQuanTam(id);
            return Ok();
        }

        [ProducesResponseType(typeof(CongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("moveToCongViec/{nguoiDungQuanTamId}"), Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> CreateCongViecMarketing(int nguoiDungQuanTamId, [FromBody] CongViecDTO congViecDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var congViec = congViecDTO.ToEntity();
            var res = await _nguoiDungQuanTamService.CreateCongViecMarketing(nguoiDungQuanTamId, congViec, hocVien.Id);
            if (!res.Succeeded) return BadRequest(res.Errors);
            return Ok(congViec);
        }
    }
}