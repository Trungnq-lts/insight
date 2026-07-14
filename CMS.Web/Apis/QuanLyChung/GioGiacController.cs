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
    public class GioGiacController : BaseApiController
    {
        private readonly IGioGiacService _service;
        public GioGiacController(IGioGiacService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetGioGiac([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = await _service.GetGioGiac(keywords);
            var gioGiac = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = gioGiac.TotalCount;
            var result = new PagedResult<ThuocTinhDanhGiaDTO>(pagination, gioGiac.Select(ThuocTinhDanhGiaDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetGioGiacById(int id)
        {
            var gioGiac = await _service.GetGioGiacById(id);
            var result = ThuocTinhDanhGiaDTO.FromEntity(gioGiac);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateGioGiac(ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var gioGiac = thuocTinhDanhGiaDTO.ToGioGiacEntity();
            await _service.CreateGioGiac(gioGiac);
            return Ok(gioGiac);
        }

        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateGioGiac(int id, [FromBody] ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var gioGiac = thuocTinhDanhGiaDTO.ToGioGiacEntity();
            await _service.UpdateGioGiac(gioGiac);
            return Ok(gioGiac);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteGioGiac(int id)
        {
            await _service.DeleteGioGiac(id);
            return Ok();
        }
    }
}
