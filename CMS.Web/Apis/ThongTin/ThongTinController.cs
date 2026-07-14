using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class ThongTinController : BaseApiController
    {
        private readonly IThongTinService _thongTinService;
        private readonly IMucThongTinService _mucThongTinService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ThongTinController(IThongTinService thongTinService,
                                  IMucThongTinService mucThongTinService,
                                  IUserService userService,
                                  UserManager<ApplicationUser> userManager)
        {
            _thongTinService = thongTinService;
            _mucThongTinService = mucThongTinService;
            _userService = userService;
            _userManager = userManager;
        }

        [ProducesResponseType(typeof(PagedResult<ThongTinDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetThongTin(
            [FromQuery] string keyword = null,
            [FromQuery] int? mucThongTinId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _thongTinService.GetThongTin(keyword, mucThongTinId);
            var thongTin = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = thongTin.TotalCount;
            var thongTinDTO = thongTin.Select(ThongTinDTO.FromEntity);
            //thongTinDTO.ToList().ForEach(x =>
            //{
            //    x.TotalBinhLuan = _thongTinService.CountBinhLuan(x.Id);
            //});
            var tempLstThongTin = thongTinDTO.ToList();
            for (int i = 0; i < tempLstThongTin.Count; i++)
            {
                tempLstThongTin[i].TotalBinhLuan = _thongTinService.CountBinhLuan(tempLstThongTin[i].Id);
            }
            thongTinDTO = tempLstThongTin;
            var result = new PagedResult<ThongTinDTO>(pagination, thongTinDTO);
            return Ok(result);
        }
        [ProducesResponseType(typeof(PagedResult<ThongTinDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("all"), Authorize]
        public async Task<IActionResult> GetAllThongTin(
            [FromQuery] string keyword = null,
            [FromQuery] int? mucThongTinId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _thongTinService.GetAllThongTin(keyword, mucThongTinId);
            var thongTin = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = thongTin.TotalCount;
            var result = new PagedResult<ThongTinDTO>(pagination, thongTin.Select(ThongTinDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(PagedResult<ThongTinDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("thongtinnoibat"), Authorize]
        public async Task<IActionResult> GetThongTinNoiBat([FromQuery] Pagination pagination = null)
        {
            var query = _thongTinService.GetThongTinNoiBat();
            var thongTin = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = thongTin.TotalCount;
            var result = new PagedResult<ThongTinDTO>(pagination, thongTin.Select(ThongTinDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(PagedResult<ThongTinDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("thongbao"), Authorize]
        public async Task<IActionResult> GetThongTinThongBao(
            [FromQuery] Pagination pagination = null)
        {
            var query = _thongTinService.GetThongTinThongBao();
            var thongTin = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = thongTin.TotalCount;
            var result = new PagedResult<ThongTinDTO>(pagination, thongTin.Select(ThongTinDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThongTinDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetThongTinById(int id)
        {
            var thongTin = await _thongTinService.GetThongTinById(id);
            var result = ThongTinDTO.FromEntity(thongTin);
            if (result == null)
                return BadRequest(new List<string>() { "Không tìm thấy bài viết!" });
            result.TotalBinhLuan = _thongTinService.CountBinhLuan(result.Id);
            return Ok(result);
        }

        [ProducesResponseType(typeof(ThongTinDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateThongTin(ThongTinDTO thongTinDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null)
                return BadRequest();
            var thongTin = thongTinDTO.ToEntity();
            await _thongTinService.CreateThongTin(thongTin, hocVien.Id);
            return Ok(thongTin);
        }
        [ProducesResponseType(typeof(ThongTinDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateThongTin(int id, [FromBody] ThongTinDTO thongTinDTO)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null)
                return Unauthorized();
            var roles = await _userManager.GetRolesAsync(user);
            bool isAdmin = false;
            if (roles.Count != 0
            && (roles.IndexOf(Roles.ADMIN) != -1
                || roles.IndexOf(Roles.TRO_GIANG) != -1))
            {
                isAdmin = true;
            }
            var thongTin = thongTinDTO.ToEntity();
            if (isAdmin)
            {
                thongTin = await _thongTinService.UpdateThongTin(thongTin);
            }
            else
            {
                var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);

                if (hocVien != null && thongTin.HocVienId == hocVien.Id)
                {
                    thongTin = await _thongTinService.UpdateThongTin(thongTin);
                }
                if (hocVien != null && thongTin.HocVienId != hocVien.Id)
                {
                    return BadRequest("Bạn không có quyền sửa bài viết này");
                }
            }
            return Ok(ThongTinDTO.FromEntity(thongTin));
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteThongTin(int id)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null)
                return Unauthorized();
            var roles = await _userManager.GetRolesAsync(user);
            bool isAdmin = false;
            if (roles.Count != 0
            && (roles.IndexOf(Roles.ADMIN) != -1
                || roles.IndexOf(Roles.TRO_GIANG) != -1))
            {
                isAdmin = true;
            }
            var thongTin = await _thongTinService.GetThongTinById(id);

            if (isAdmin)
            {
                await _thongTinService.DeleteThongTin(id);
            }
            else
            {
                var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
                if (hocVien != null && thongTin.HocVienId == hocVien.Id)
                {
                    await _thongTinService.DeleteThongTin(id);
                }
                if (hocVien != null && thongTin.HocVienId != hocVien.Id)
                {
                    return BadRequest("Bạn không có quyền xóa bài viết này");
                }
            }

            return Ok();
        }
    }
}