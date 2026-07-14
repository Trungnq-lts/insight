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
    public class LoaiHocLieuController : BaseApiController
    {
        private readonly ILoaiHocLieuService _loaiHocLieuService;

        public LoaiHocLieuController(ILoaiHocLieuService loaiHocLieuService)
        {
            _loaiHocLieuService = loaiHocLieuService;
        }

        [ProducesResponseType(typeof(PagedResult<LoaiHocLieuDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLoaiHocLieu([FromQuery] string keywords = null, [FromQuery] int? chiTietMonId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _loaiHocLieuService.GetLoaiHocLieu(keywords);

            var res = query.Select(x => new LoaiHocLieuDTO()
            {
                Id = x.Id,
                MoTa = x.MoTa,
                TenLoai = x.TenLoai,
            });
            if (chiTietMonId.HasValue)
                res = query.Select(x => new LoaiHocLieuDTO()
                {
                    Id = x.Id,
                    MoTa = x.MoTa,
                    TenLoai = x.TenLoai,
                    HocLieuChiTietMon = x.HocLieuChiTietMon.Where(x => x.ChiTietMonHocId == chiTietMonId).Select(y => new HocLieuChiTietMonDTO()
                    {
                        ChiTietMonHocId = y.ChiTietMonHocId,
                        Id = y.Id,
                        LinkFile = y.LinkFile,
                        LoaiHocLieuId = y.LoaiHocLieuId
                    })
                });
            var loaiHocLieu = PagedList.Create(res, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = loaiHocLieu.TotalCount;
            var result = new PagedResult<LoaiHocLieuDTO>(pagination, loaiHocLieu);
            return Ok(result);
        }

        [ProducesResponseType(typeof(LoaiHocLieuDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLoaiHocLieuById(int id)
        {
            var loaiHocLieu = await _loaiHocLieuService.GetLoaiHocLieuById(id);
            var result = LoaiHocLieuDTO.FromEntity(loaiHocLieu);
            return Ok(result);
        }

        [ProducesResponseType(typeof(LoaiHocLieuDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateLoaiHocLieu(LoaiHocLieuDTO loaiHocLieuDTO)
        {
            var loaiHocLieu = loaiHocLieuDTO.ToEntity();
            await _loaiHocLieuService.CreateLoaiHocLieu(loaiHocLieu);
            return Ok(loaiHocLieu);
        }

        [ProducesResponseType(typeof(LoaiHocLieuDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateLoaiHocLieu(int id, [FromBody] LoaiHocLieuDTO loaiHocLieuDTO)
        {
            var loaiHocLieu = loaiHocLieuDTO.ToEntity();
            await _loaiHocLieuService.UpdateLoaiHocLieu(loaiHocLieu);
            return Ok(loaiHocLieu);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteLoaiHocLieu(int id)
        {
            await _loaiHocLieuService.DeleteLoaiHocLieu(id);
            return Ok();
        }
    }
}