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
    public class TuHocController : BaseApiController
    {
        private readonly ITuHocService _service;
        public TuHocController(ITuHocService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetTuHoc([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = await _service.GetTuHoc(keywords);
            var tuHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tuHoc.TotalCount;
            var result = new PagedResult<ThuocTinhDanhGiaDTO>(pagination, tuHoc.Select(ThuocTinhDanhGiaDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetTuHocById(int id)
        {
            var tuHoc = await _service.GetTuHocById(id);
            var result = ThuocTinhDanhGiaDTO.FromEntity(tuHoc);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateTuHoc(ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var tuHoc = thuocTinhDanhGiaDTO.ToTuHocEntity();
            await _service.CreateTuHoc(tuHoc);
            return Ok(tuHoc);
        }

        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateTuHoc(int id, [FromBody] ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var tuHoc = thuocTinhDanhGiaDTO.ToTuHocEntity();
            await _service.UpdateTuHoc(tuHoc);
            return Ok(tuHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTuHoc(int id)
        {
            await _service.DeleteTuHoc(id);
            return Ok();
        }
    }
}
