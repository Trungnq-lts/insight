using CMS.Core.Enums;
using CMS.Core.Extensions;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis
{
    public class TuongTacController : BaseApiController
    {
        private readonly ITuongTacService _tuongTacService;
        private readonly IThongTinService _thongTinService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        public TuongTacController(ITuongTacService tuongTacService,
                                  IUserService userService,
                                  IThongTinService thongTinService,
                                  UserManager<ApplicationUser> userManager)
        {
            _tuongTacService = tuongTacService;
            _thongTinService = thongTinService;
            _userService = userService;
            _userManager = userManager;
        }
        [ProducesResponseType(typeof(PagedResult<TuongTacDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("dsbinhluan/{thongTinId}"), Authorize]
        public async Task<IActionResult> GetTuongTacByThongTinId(int thongTinId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _tuongTacService.GetTuongTacByThongTinId(thongTinId);
            var tuongTac = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tuongTac.TotalCount;
            var result = new PagedResult<TuongTacDTO>(pagination, tuongTac.Select(TuongTacDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(TuongTacDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetTuongTacById(int id)
        {
            var tuongTac = await _tuongTacService.GetTuongTacById(id);
            var result = TuongTacDTO.FromEntity(tuongTac);
            return Ok(result);
        }
        [ProducesResponseType(typeof(TuongTacDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateTuongTac(TuongTacDTO tuongTacDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null)
                return Unauthorized();
            var tuongTac = tuongTacDTO.ToEntity();
            if (tuongTac.NoiDungBinhLuan.IsNullOrEmpty())
                return BadRequest();
            tuongTac = await _tuongTacService.CreateTuongTac(tuongTac, hocVien.Id);
            return Ok(TuongTacDTO.FromEntity(tuongTac));
        }
        [ProducesResponseType(typeof(TuongTacDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateTuongTac(int id, [FromBody] TuongTacDTO tuongTacDTO)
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
            var tuongTac = tuongTacDTO.ToEntity();
            if (isAdmin)
            {
                await _tuongTacService.UpdateTuongTac(tuongTac);
            }
            else
            {
                var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);

                if (hocVien != null && tuongTac.HocVienId == hocVien.Id)
                {
                    await _tuongTacService.UpdateTuongTac(tuongTac);
                }
                if (hocVien != null && tuongTac.HocVienId != hocVien.Id)
                {
                    return BadRequest("Bạn không có quyền sửa bình luận này");
                }
            }
            return Ok(tuongTac);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteTuongTac(int id)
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
            var tuongTac = await _tuongTacService.GetTuongTacById(id);
            if (isAdmin)
            {
                await _tuongTacService.DeleteTuongTac(id);
            }
            else
            {
                var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);

                if (hocVien != null && tuongTac.HocVienId == hocVien.Id)
                {
                    await _tuongTacService.DeleteTuongTac(id);
                }
                if (hocVien != null && tuongTac.HocVienId != hocVien.Id)
                {
                    return BadRequest("Bạn không có quyền xóa bình luận này");
                }
            }

            return Ok();
        }
    }
}
