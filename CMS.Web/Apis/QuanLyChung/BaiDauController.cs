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
    public class BaiDauController : BaseApiController
    {
        private readonly IBaiDauService _baiDauService;
        public BaiDauController(IBaiDauService baiDauService)
        {
            _baiDauService = baiDauService;
        }
        [ProducesResponseType(typeof(PagedResult<BaiDauDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetBaiDau([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _baiDauService.GetBaiDau(keywords);
            var baiDau = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baiDau.TotalCount;
            var result = new PagedResult<BaiDauDTO>(pagination, baiDau.Select(BaiDauDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(BaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetBaiDauById(int id)
        {
            var baiDau = await _baiDauService.GetBaiDauById(id);
            var result = BaiDauDTO.FromEntity(baiDau);
            return Ok(result);
        }
        [ProducesResponseType(typeof(BaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateBaiDau(BaiDauDTO baiDauDTO)
        {
            var baiDau = baiDauDTO.ToEntity();
            await _baiDauService.CreateBaiDau(baiDau);
            return Ok(baiDau);
        }

        [ProducesResponseType(typeof(BaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateBaiDau(int id, [FromBody] BaiDauDTO baiDauDTO)
        {
            var baiDau = baiDauDTO.ToEntity();
            await _baiDauService.UpdateBaiDau(baiDau);
            return Ok(baiDau);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteBaiDau(int id)
        {
            await _baiDauService.DeleteBaiDau(id);
            return Ok();
        }

    }

}