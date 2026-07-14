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
    public class KhaNangTuongTacController: BaseApiController
    {
        private readonly IKhaNangTuongTacService _service;
        public KhaNangTuongTacController(IKhaNangTuongTacService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetTuongTac([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = await _service.GetTuongTac(keywords);
            var tuongTac = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tuongTac.TotalCount;
            var result = new PagedResult<ThuocTinhDanhGiaDTO>(pagination, tuongTac.Select(ThuocTinhDanhGiaDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetTuongTacById(int id)
        {
            var tuongTac = await _service.GetTuongTacById(id);
            var result = ThuocTinhDanhGiaDTO.FromEntity(tuongTac);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateTuongTac(ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var tuongTac = thuocTinhDanhGiaDTO.ToTuongTacEntity();
            await _service.CreateTuongTac(tuongTac);
            return Ok(tuongTac);
        }

        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateTuongTac(int id, [FromBody] ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var tuongTac = thuocTinhDanhGiaDTO.ToTuongTacEntity();
            await _service.UpdateTuongTac(tuongTac);
            return Ok(tuongTac);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTuongTac(int id)
        {
            await _service.DeleteTuongTac(id);
            return Ok();
        }
    }
}
