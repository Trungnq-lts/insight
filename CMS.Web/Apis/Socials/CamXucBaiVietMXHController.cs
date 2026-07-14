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
    public class CamXucBaiVietMXHController : BaseApiController
    {
        private readonly ICamXucBaiVietMXHService _camXucBaiVietMXHService;
        private readonly IUserService _userService;
        public CamXucBaiVietMXHController(
            ICamXucBaiVietMXHService camXucBaiVietMXHService,
            IUserService userService)
        {
            _camXucBaiVietMXHService = camXucBaiVietMXHService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<CamXucBaiVietMXHDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetCamXucBaiVietMXH([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _camXucBaiVietMXHService.GetCamXucBaiVietMXH(keywords);
            var camXucBaiVietMXH = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = camXucBaiVietMXH.TotalCount;
            var result = new PagedResult<CamXucBaiVietMXHDTO>(pagination, camXucBaiVietMXH.Select(CamXucBaiVietMXHDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(CamXucBaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetCamXucBaiVietMXHById(int id)
        {
            var camXucBaiVietMXH = await _camXucBaiVietMXHService.GetCamXucBaiVietMXHById(id);
            var result = CamXucBaiVietMXHDTO.FromEntity(camXucBaiVietMXH);
            return Ok(result);
        }

        [ProducesResponseType(typeof(CamXucBaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("{baiVietId}"), Authorize]
        public async Task<IActionResult> CreateCamXucBaiVietMXH(int baiVietId, CamXucBaiVietMXHDTO camXucBaiVietMXHDTO)
        {
            var taiKhoan = await _userService.GetTaiKhoanMXHByUsername(User.Identity.Name);
            if (taiKhoan == null) return Unauthorized();
            var camXucBaiVietMXH = camXucBaiVietMXHDTO.ToEntity();
            camXucBaiVietMXH = await _camXucBaiVietMXHService.CreateCamXucBaiVietMXH(camXucBaiVietMXH, baiVietId, taiKhoan.Id);
            return Ok(CamXucBaiVietMXHDTO.FromEntity(camXucBaiVietMXH));
        }

        [ProducesResponseType(typeof(CamXucBaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateCamXucBaiVietMXH(int id, [FromBody] CamXucBaiVietMXHDTO camXucBaiVietMXHDTO)
        {
            var camXucBaiVietMXH = camXucBaiVietMXHDTO.ToEntity();
            await _camXucBaiVietMXHService.UpdateCamXucBaiVietMXH(camXucBaiVietMXH);
            return Ok(camXucBaiVietMXH);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteCamXucBaiVietMXH(int id)
        {
            await _camXucBaiVietMXHService.DeleteCamXucBaiVietMXH(id);
            return Ok();
        }
    }
}