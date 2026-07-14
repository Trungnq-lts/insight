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
    public class MaNguonController : BaseApiController
    {
        private readonly IMaNguonService _service;
        public MaNguonController(IMaNguonService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetMaNguon([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = await _service.GetMaNguon(keywords);
            var maNguon = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = maNguon.TotalCount;
            var result = new PagedResult<ThuocTinhDanhGiaDTO>(pagination, maNguon.Select(ThuocTinhDanhGiaDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetMaNguonById(int id)
        {
            var maNguon = await _service.GetMaNguonById(id);
            var result = ThuocTinhDanhGiaDTO.FromEntity(maNguon);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateMaNguon(ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var maNguon = thuocTinhDanhGiaDTO.ToMaNguonEntity();
            await _service.CreateMaNguon(maNguon);
            return Ok(maNguon);
        }

        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateMaNguon(int id, [FromBody] ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var maNguon = thuocTinhDanhGiaDTO.ToMaNguonEntity();
            await _service.UpdateMaNguon(maNguon);
            return Ok(maNguon);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteMaNguon(int id)
        {
            await _service.DeleteMaNguon(id);
            return Ok();
        }
    }
}
