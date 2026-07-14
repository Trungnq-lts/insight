using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CMS.Web.Apis.TaskManagement
{
    public class UserController : BaseApiController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [ProducesResponseType(typeof(PagedResult<HocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetHocVienByUsername()
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            var result = HocVienDTO.FromEntity(hocVien);
            return Ok(result);
        }
    }
}
