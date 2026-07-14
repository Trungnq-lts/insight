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
    public class KhoaMonHocController : BaseApiController
    {
        private readonly IKhoaMonHocService _khoaMonHocService;

        public KhoaMonHocController(IKhoaMonHocService khoaMonHocService)
        {
            _khoaMonHocService = khoaMonHocService;
        }

        [ProducesResponseType(typeof(PagedResult<KhoaMonHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetKhoaMonHoc([FromQuery] string keywords = null, int? khoaHocId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _khoaMonHocService.GetKhoaMonHoc(keywords, khoaHocId);
            var khoaMonHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = khoaMonHoc.TotalCount;
            var result = new PagedResult<KhoaMonHocDTO>(pagination, khoaMonHoc.Select(KhoaMonHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(KhoaMonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetKhoaMonHocById(int id)
        {
            var khoaMonHoc = await _khoaMonHocService.GetKhoaMonHocById(id);
            var result = KhoaMonHocDTO.FromEntity(khoaMonHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(KhoaMonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateKhoaMonHoc(KhoaMonHocDTO khoaMonHocDTO)
        {
            var khoaMonHoc = khoaMonHocDTO.ToEntity();
            await _khoaMonHocService.CreateKhoaMonHoc(khoaMonHoc);
            return Ok(khoaMonHoc);
        }

        [ProducesResponseType(typeof(KhoaMonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateKhoaMonHoc(int id, [FromBody] KhoaMonHocDTO khoaMonHocDTO)
        {
            var khoaMonHoc = khoaMonHocDTO.ToEntity();
            await _khoaMonHocService.UpdateKhoaMonHoc(khoaMonHoc);
            return Ok(khoaMonHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteKhoaMonHoc(int id)
        {
            await _khoaMonHocService.DeleteKhoaMonHoc(id);
            return Ok();
        }
    }
}