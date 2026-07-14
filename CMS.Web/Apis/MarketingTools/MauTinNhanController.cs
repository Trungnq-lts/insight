using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class MauTinNhanController : BaseApiController
    {
        private readonly IMauTinNhanService _mauTinNhanService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;

        public MauTinNhanController(IMauTinNhanService mauTinNhanService,
                                    UserManager<ApplicationUser> userManager,
                                    IUserService userService)
        {
            _mauTinNhanService = mauTinNhanService;
            _userManager = userManager;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<MauTinNhanDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> GetMauTinNhan(
            [FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _mauTinNhanService.GetMauTinNhan(keywords);
            var mauTinNhan = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = mauTinNhan.TotalCount;
            var result = new PagedResult<MauTinNhanDTO>(pagination, mauTinNhan.Select(MauTinNhanDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(MauTinNhanDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> GetMauTinNhanById(int id)
        {
            var mauTinNhan = await _mauTinNhanService.GetMauTinNhanById(id);
            var result = MauTinNhanDTO.FromEntity(mauTinNhan);
            return Ok(result);
        }

        [ProducesResponseType(typeof(MauTinNhanDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> CreateMauTinNhan(MauTinNhanDTO mauTinNhanDTO)
        {
            //var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            //if (user == null) return Unauthorized();
            //var roles = await _userManager.GetRolesAsync(user);
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var mauTinNhan = mauTinNhanDTO.ToEntity();
            await _mauTinNhanService.CreateMauTinNhan(mauTinNhan, hocVien.Id);
            mauTinNhan.TinNhans = null;
            return Ok(mauTinNhan);
        }

        [ProducesResponseType(typeof(MauTinNhanDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> UpdateMauTinNhan(int id, [FromBody] MauTinNhanDTO mauTinNhanDTO)
        {
            //var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            //if (user == null) return Unauthorized();
            //var roles = await _userManager.GetRolesAsync(user);
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var mauTinNhan = mauTinNhanDTO.ToEntity();
            await _mauTinNhanService.UpdateMauTinNhan(mauTinNhan, hocVien.Id);
            mauTinNhan.TinNhans = null;
            return Ok(mauTinNhan);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN_MARKETING)]
        public async Task<IActionResult> DeleteMauTinNhan(int id)
        {
            await _mauTinNhanService.DeleteMauTinNhan(id);
            return Ok();
        }
    }
}