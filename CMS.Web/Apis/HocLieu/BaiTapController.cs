using CMS.Core.Enums;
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
    public class BaiTapController : BaseApiController
    {
        private readonly IBaiTapService _baiTapService;

        public BaiTapController(IBaiTapService baiTapService)
        {
            _baiTapService = baiTapService;
        }

        [ProducesResponseType(typeof(PagedResult<BaiTapDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetBaiTap([FromQuery] string keywords = null,
            [FromQuery] int? monHocId = null,
            [FromQuery] int? chiTietMonHocId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _baiTapService.GetBaiTap(keywords, chiTietMonHocId, monHocId);
            var baiTap = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baiTap.TotalCount;
            var result = new PagedResult<BaiTapDTO>(pagination, baiTap.Select(BaiTapDTO.FromEntity));
            return Ok(result);
        }


        [ProducesResponseType(typeof(BaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetBaiTapById(int id)
        {
            var baiTap = await _baiTapService.GetBaiTapById(id);
            var result = BaiTapDTO.FromEntity(baiTap);
            return Ok(result);
        }

        [ProducesResponseType(typeof(BaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateBaiTap(BaiTapDTO baiTapDTO)
        {
            var baiTap = baiTapDTO.ToEntity();
            await _baiTapService.CreateBaiTap(baiTap);
            baiTapDTO.Id = baiTap.Id;
            return Ok(baiTapDTO);
        }

        [ProducesResponseType(typeof(BaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateBaiTap(int id, [FromBody] BaiTapDTO baiTapDTO)
        {
            var baiTap = baiTapDTO.ToEntity();
            await _baiTapService.UpdateBaiTap(baiTap);
            baiTap.TepYeuCau = null;
            return Ok(baiTapDTO);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteBaiTap(int id)
        {
            await _baiTapService.DeleteBaiTap(id);
            return Ok();
        }
    }
}