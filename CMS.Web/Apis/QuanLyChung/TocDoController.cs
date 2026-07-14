using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Infrastructure;
using CMS.Web.ApiModels.QuanLyChung;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

namespace CMS.Web.Apis.QuanLyChung
{
    public class TocDoController : BaseApiController
    {
        private readonly ITocDoService _service;
        public TocDoController(ITocDoService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetTocDo([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = await _service.GetTocDo(keywords);
            var tocDo = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tocDo.TotalCount;
            var result = new PagedResult<ThuocTinhDanhGiaDTO>(pagination, tocDo.Select(ThuocTinhDanhGiaDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetTocDoById(int id)
        {
            var tocDo = await _service.GetTocDoById(id);
            var result = ThuocTinhDanhGiaDTO.FromEntity(tocDo);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateTocDo(ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var tocDo = thuocTinhDanhGiaDTO.ToTocDoEntity();
            await _service.CreateTocDo(tocDo);
            return Ok(tocDo);
        }

        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateTocDo(int id, [FromBody] ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var tocDo = thuocTinhDanhGiaDTO.ToTocDoEntity();
            await _service.UpdateTocDo(tocDo);
            return Ok(tocDo);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTocDo(int id)
        {
            await _service.DeleteTocDo(id);
            return Ok();
        }
    }
}
