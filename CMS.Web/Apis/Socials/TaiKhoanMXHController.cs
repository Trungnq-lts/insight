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
    public class TaiKhoanMXHController : BaseApiController
    {
        private readonly ITaiKhoanMXHService _taiKhoanMXHService;
        private readonly IUserService _userService;
        public TaiKhoanMXHController(ITaiKhoanMXHService taiKhoanMXHService,
                                     IUserService userService)
        {
            _taiKhoanMXHService = taiKhoanMXHService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<TaiKhoanMXHDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetTaiKhoanMXH([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _taiKhoanMXHService.GetTaiKhoanMXH(keywords);
            var taiKhoanMXH = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = taiKhoanMXH.TotalCount;
            var result = new PagedResult<TaiKhoanMXHDTO>(pagination, taiKhoanMXH.Select(TaiKhoanMXHDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(TaiKhoanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("profile/{username}"), Authorize]
        public async Task<IActionResult> GetTaiKhoanMXHByUsername(string username)
        {
            var taiKhoanMXH = await _userService.GetTaiKhoanMXHByUsername(username);
            var result = TaiKhoanMXHDTO.FromEntity(taiKhoanMXH);
            return Ok(result);
        }
        [ProducesResponseType(typeof(TaiKhoanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("myaccount"), Authorize]
        public async Task<IActionResult> GetTaiKhoanCuaToi()
        {
            var taiKhoanMXH = await _userService.GetTaiKhoanMXHByUsername(User.Identity.Name);
            if (taiKhoanMXH == null) return Unauthorized();
            var result = TaiKhoanMXHDTO.FromEntity(taiKhoanMXH);
            return Ok(result);
        }
        [ProducesResponseType(typeof(TaiKhoanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetTaiKhoanMXHById(int id)
        {
            var taiKhoanMXH = await _taiKhoanMXHService.GetTaiKhoanMXHById(id);
            var result = TaiKhoanMXHDTO.FromEntity(taiKhoanMXH);
            return Ok(result);
        }

        [ProducesResponseType(typeof(TaiKhoanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateTaiKhoanMXH(TaiKhoanMXHDTO taiKhoanMXHDTO)
        {
            var taiKhoanMXH = taiKhoanMXHDTO.ToEntity();
            await _taiKhoanMXHService.CreateTaiKhoanMXH(taiKhoanMXH);
            return Ok(taiKhoanMXH);
        }

        [ProducesResponseType(typeof(TaiKhoanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateTaiKhoanMXH(int id, [FromBody] TaiKhoanMXHDTO taiKhoanMXHDTO)
        {
            var taiKhoanMXH = taiKhoanMXHDTO.ToEntity();
            await _taiKhoanMXHService.UpdateTaiKhoanMXH(taiKhoanMXH);
            return Ok(taiKhoanMXH);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteTaiKhoanMXH(int id)
        {
            await _taiKhoanMXHService.DeleteTaiKhoanMXH(id);
            return Ok();
        }
    }
}