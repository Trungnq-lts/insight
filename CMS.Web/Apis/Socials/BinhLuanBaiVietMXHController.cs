using CMS.Core.Extensions;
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
    public class BinhLuanBaiVietMXHController : BaseApiController
    {
        private readonly IBinhLuanBaiVietMXHService _binhLuanBaiVietMXHService;
        private readonly IUserService _userService;

        public BinhLuanBaiVietMXHController(
            IBinhLuanBaiVietMXHService binhLuanBaiVietMXHService,
            IUserService userService)
        {
            _binhLuanBaiVietMXHService = binhLuanBaiVietMXHService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<BinhLuanBaiVietMXHDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetBinhLuanBaiVietMXH([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _binhLuanBaiVietMXHService.GetBinhLuanBaiVietMXH(keywords);
            var binhLuanBaiVietMXH = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = binhLuanBaiVietMXH.TotalCount;
            var result = new PagedResult<BinhLuanBaiVietMXHDTO>(pagination, binhLuanBaiVietMXH.Select(BinhLuanBaiVietMXHDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(PagedResult<BinhLuanBaiVietMXHDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("dsBinhLuan/{baiVietId}"), Authorize]
        public async Task<IActionResult> GetBinhLuanByBaiVietMXHId(
            int baiVietId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _binhLuanBaiVietMXHService.GetBinhLuanByBaiVietMXHId(baiVietId);
            var binhLuanBaiVietMXH = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = binhLuanBaiVietMXH.TotalCount;
            var result = new PagedResult<BinhLuanBaiVietMXHDTO>(pagination, binhLuanBaiVietMXH.Select(BinhLuanBaiVietMXHDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(BinhLuanBaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetBinhLuanBaiVietMXHById(int id)
        {
            var binhLuanBaiVietMXH = await _binhLuanBaiVietMXHService.GetBinhLuanBaiVietMXHById(id);
            var result = BinhLuanBaiVietMXHDTO.FromEntity(binhLuanBaiVietMXH);
            return Ok(result);
        }

        [ProducesResponseType(typeof(BinhLuanBaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateBinhLuanBaiVietMXH(BinhLuanBaiVietMXHDTO binhLuanBaiVietMXHDTO)
        {
            var taiKhoanMXH = await _userService.GetTaiKhoanMXHByUsername(User.Identity.Name);
            if (taiKhoanMXH == null) return Unauthorized();
            var binhLuan = binhLuanBaiVietMXHDTO.ToEntity();
            if (binhLuan.NoiDungBinhLuan.IsNullOrEmpty() || binhLuan.NoiDungBinhLuan.Trim() == "")
                return BadRequest("Hãy bình luận nội dung gì đó!");
            binhLuan = await _binhLuanBaiVietMXHService.CreateBinhLuanBaiVietMXH(binhLuan, taiKhoanMXH.Id);
            return Ok(BinhLuanBaiVietMXHDTO.FromEntity(binhLuan));
        }

        [ProducesResponseType(typeof(BinhLuanBaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateBinhLuanBaiVietMXH(int id, [FromBody] BinhLuanBaiVietMXHDTO binhLuanBaiVietMXHDTO)
        {
            var binhLuanBaiVietMXH = binhLuanBaiVietMXHDTO.ToEntity();
            await _binhLuanBaiVietMXHService.UpdateBinhLuanBaiVietMXH(binhLuanBaiVietMXH);
            return Ok(binhLuanBaiVietMXH);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteBinhLuanBaiVietMXH(int id)
        {
            await _binhLuanBaiVietMXHService.DeleteBinhLuanBaiVietMXH(id);
            return Ok();
        }
    }
}