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
    public class BaiVietMXHController : BaseApiController
    {
        private readonly IBaiVietMXHService _baiVietMXHService;
        private readonly IUserService _userService;
        public BaiVietMXHController(IBaiVietMXHService baiVietMXHService,
                                    IUserService userService)
        {
            _baiVietMXHService = baiVietMXHService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<BaiVietMXHDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetBaiVietMXH([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _baiVietMXHService.GetBaiVietMXH(keywords);
            var baiVietMXH = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baiVietMXH.TotalCount;
            var result = new PagedResult<BaiVietMXHDTO>(pagination, baiVietMXH.Select(BaiVietMXHDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(PagedResult<BaiVietMXHDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("user/{username}"), Authorize]
        public async Task<IActionResult> GetBaiVietMXHByUsername(
            string username,
            [FromQuery] Pagination pagination = null)
        {
            var taiKhoan = await _userService.GetTaiKhoanMXHByUsername(username);
            if (taiKhoan == null) return BadRequest();
            var query = _baiVietMXHService.GetBaiVietMXHByTKMXH(taiKhoan.Id);
            var baiVietMXH = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baiVietMXH.TotalCount;
            var baiVietDTO = baiVietMXH.Select(BaiVietMXHDTO.FromEntity);
            var tempLstBaiViet = baiVietDTO.ToList();
            for (int i = 0; i < tempLstBaiViet.Count; i++)
            {
                tempLstBaiViet[i].TotalBinhLuan = _baiVietMXHService.CountBinhLuan(tempLstBaiViet[i].Id);
            }
            baiVietDTO = tempLstBaiViet;
            var result = new PagedResult<BaiVietMXHDTO>(pagination, baiVietDTO);
            return Ok(result);
        }
        [ProducesResponseType(typeof(BaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetBaiVietMXHById(int id)
        {
            var baiVietMXH = await _baiVietMXHService.GetBaiVietMXHById(id);
            var result = BaiVietMXHDTO.FromEntity(baiVietMXH);
            return Ok(result);
        }

        [ProducesResponseType(typeof(BaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateBaiVietMXH(BaiVietMXHDTO baiVietMXHDTO)
        {
            var taiKhoan = await _userService.GetTaiKhoanMXHByUsername(User.Identity.Name);
            if (taiKhoan == null) return Unauthorized();
            var baiVietMXH = baiVietMXHDTO.ToEntity();
            await _baiVietMXHService.CreateBaiVietMXH(baiVietMXH, taiKhoan.Id);
            return Ok(baiVietMXH);
        }

        [ProducesResponseType(typeof(BaiVietMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateBaiVietMXH(int id, [FromBody] BaiVietMXHDTO baiVietMXHDTO)
        {
            var baiVietMXH = baiVietMXHDTO.ToEntity();
            await _baiVietMXHService.UpdateBaiVietMXH(baiVietMXH);
            return Ok(baiVietMXH);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize]
        public async Task<IActionResult> DeleteBaiVietMXH(int id)
        {
            await _baiVietMXHService.DeleteBaiVietMXH(id);
            return Ok();
        }
    }
}