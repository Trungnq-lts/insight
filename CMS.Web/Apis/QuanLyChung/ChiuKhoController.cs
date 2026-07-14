using CMS.Core.Enums;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using CMS.Core.Services.QuanLyChung;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Web.ApiModels.QuanLyChung;
using System.Linq;

namespace CMS.Web.Apis.QuanLyChung
{

    public class ChiuKhoController : BaseApiController
    {
        private readonly IChiuKhoService _chiuKhoService;
        public ChiuKhoController(IChiuKhoService chiuKhoService)
        {
            _chiuKhoService = chiuKhoService;
        }
        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetChiuKho([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = await _chiuKhoService.GetChiuKho(keywords);
            var chiuKho = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = chiuKho.TotalCount;
            var result = new PagedResult<ThuocTinhDanhGiaDTO>(pagination, chiuKho.Select(ThuocTinhDanhGiaDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetChiuKhoById(int id)
        {
            var chiuKho = await _chiuKhoService.GetChiuKhoById(id);
            var result = ThuocTinhDanhGiaDTO.FromEntity(chiuKho);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateChiuKho(ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var chiuKho = thuocTinhDanhGiaDTO.ToChiuKhoEntity();
            await _chiuKhoService.CreateChiuKho(chiuKho);
            return Ok(chiuKho);
        }

        [ProducesResponseType(typeof(ThuocTinhDanhGiaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateChiuKho(int id, [FromBody] ThuocTinhDanhGiaDTO thuocTinhDanhGiaDTO)
        {
            var chiuKho = thuocTinhDanhGiaDTO.ToChiuKhoEntity();
            await _chiuKhoService.UpdateChiuKho(chiuKho);
            return Ok(chiuKho);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTrangThai(int id)
        {
            await _chiuKhoService.DeleteChiuKho(id);
            return Ok();
        }
    }
}
