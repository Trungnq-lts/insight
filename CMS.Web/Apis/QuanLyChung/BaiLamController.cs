using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Core.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis
{
    public class BaiLamController : BaseApiController
    {
        private readonly IBaiLamService _baiLamService;
        public BaiLamController(IBaiLamService baiLamService)
        {
            _baiLamService = baiLamService;
        }

        [ProducesResponseType(typeof(PagedResult<BaiLamDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public IActionResult GetBaiLam([FromQuery] int? baiThiDauId = null, int? baiLamId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _baiLamService.GetBaiLam(baiThiDauId, baiLamId);
            var baiLam = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baiLam.TotalCount;
            var result = new PagedResult<BaiLamDTO>(pagination, baiLam.Select(BaiLamDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(BaiLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetBaiLamById(int id)
        {
            var baiLam = await _baiLamService.GetBaiLamById(id);
            var result = BaiLamDTO.FromEntity(baiLam);
            return Ok(result);
        }

        [ProducesResponseType(typeof(BaiLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateBaiLam(BaiLamDTO baiLamDTO)
        {
            var baiLam = baiLamDTO.ToEntity();
            await _baiLamService.CreateBaiLam(baiLam);
            return Ok(baiLam);
        }

        [ProducesResponseType(typeof(BaiLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateBaiLam(int id, [FromBody] BaiLamDTO baiLamDTO)
        {
            var baiLam = baiLamDTO.ToEntity();
            await _baiLamService.UpdateBaiLam(baiLam);
            return Ok(baiLam);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteBaiLam(int id)
        {
            await _baiLamService.DeleteBaiLam(id);
            return Ok();
        }
    }
}