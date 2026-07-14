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
    public class GiaiDauController : BaseApiController
    {
        private readonly IGiaiDauService _service;
        public GiaiDauController(IGiaiDauService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<GiaiDauDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetGiaiDau(
            [FromQuery] string keywords = null,
            [FromQuery] int? theThucThiDauId = null,
            [FromQuery] int? soVong = null,
            [FromQuery] int? gioiHanDoiThu = null,
            [FromQuery] int? gioiHanElo = null,
            [FromQuery] int? ngonNguDauId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _service.GetGiaiDau(keywords, theThucThiDauId, soVong, gioiHanDoiThu, gioiHanElo, ngonNguDauId);
            var GiaiDau = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = GiaiDau.TotalCount;
            var result = new PagedResult<GiaiDauDTO>(pagination, GiaiDau.Select(GiaiDauDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(GiaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetGiaiDauById(int id)
        {
            var GiaiDau = await _service.GetGiaiDauById(id);
            var result = GiaiDauDTO.FromEntity(GiaiDau);
            return Ok(result);
        }
        [ProducesResponseType(typeof(GiaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateGiaiDau(GiaiDauDTO GiaiDauDTO)
        {
            var GiaiDau = GiaiDauDTO.ToEntity();
            await _service.CreateGiaiDau(GiaiDau);
            return Ok(GiaiDau);
        }

        [ProducesResponseType(typeof(GiaiDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateGiaiDau(int id, [FromBody] GiaiDauDTO GiaiDauDTO)
        {
            var GiaiDau = GiaiDauDTO.ToEntity();
            await _service.UpdateGiaiDau(GiaiDau);
            return Ok(GiaiDau);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteGiaiDau(int id)
        {
            await _service.DeleteGiaiDau(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("ketqua/{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> KetQuaGiaiDau(int id)
        {
            var result = await _service.KetQuaGiaiDau(id);
            return Ok(GiaiDauDTO.FromEntity( result));
        }
    }
}
