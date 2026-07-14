using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis
{
    public class BaiThiDauController : BaseApiController
    {
        private readonly IBaiThiDauService _baiThiDauService;
        public BaiThiDauController(IBaiThiDauService baiThiDauService)
        {
            _baiThiDauService = baiThiDauService;
        }

        [ProducesResponseType(typeof(PagedResult<BaiThiDauDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public IActionResult GetBaiThiDau([FromQuery] int? vongDauId = null, int? baiDauId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _baiThiDauService.GetBaiThiDau(vongDauId, baiDauId);
            var baiThiDau = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baiThiDau.TotalCount;
            var result = new PagedResult<BaiThiDauDTO>(pagination, baiThiDau.Select(BaiThiDauDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(BaiThiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetBaiThiDauById(int id)
        {
            var baiThiDau = await _baiThiDauService.GetBaiThiDauById(id);
            var result = BaiThiDauDTO.FromEntity(baiThiDau);
            return Ok(result);
        }

        [ProducesResponseType(typeof(BaiThiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateBaiThiDau(BaiThiDauDTO baiThiDauDTO)
        {
            var baiThiDau = baiThiDauDTO.ToEntity();
            await _baiThiDauService.CreateBaiThiDau(baiThiDau);
            return Ok(baiThiDau);
        }

        [ProducesResponseType(typeof(BaiThiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateBaiThiDau(int id, [FromBody] BaiThiDauDTO baiThiDauDTO)
        {
            var baiThiDau = baiThiDauDTO.ToEntity();
            await _baiThiDauService.UpdateBaiThiDau(baiThiDau);
            return Ok(baiThiDau);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteBaiLam(int id)
        {
            await _baiThiDauService.DeleteBaiThiDau(id);
            return Ok();
        }
    }
}