using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;

namespace CMS.Web.Apis
{
    public class DanhGiaLamBaiTapController : BaseApiController
    {
        private readonly IDanhGiaLamBaiTapService _DanhGiaLamBaiTapService;
        public DanhGiaLamBaiTapController(IDanhGiaLamBaiTapService DanhGiaLamBaiTapService)
        {
            _DanhGiaLamBaiTapService = DanhGiaLamBaiTapService;
        }
        [ProducesResponseType(typeof(PagedResult<DanhGiaLamBaiTapDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDanhGiaLamBaiTap([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _DanhGiaLamBaiTapService.GetDanhGiaLamBaiTap(keywords);
            var DanhGiaLamBaiTap = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = DanhGiaLamBaiTap.TotalCount;
            var result = new PagedResult<DanhGiaLamBaiTapDTO>(pagination, DanhGiaLamBaiTap.Select(DanhGiaLamBaiTapDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(DanhGiaLamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDanhGiaLamBaiTapById(int id)
        {
            var DanhGiaLamBaiTap = await _DanhGiaLamBaiTapService.GetDanhGiaLamBaiTapById(id);
            var result = DanhGiaLamBaiTapDTO.FromEntity(DanhGiaLamBaiTap);
            return Ok(result);
        }
        [ProducesResponseType(typeof(DanhGiaLamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateDanhGiaLamBaiTap(DanhGiaLamBaiTapDTO DanhGiaLamBaiTapDTO)
        {
            var DanhGiaLamBaiTap = DanhGiaLamBaiTapDTO.ToEntity();
            await _DanhGiaLamBaiTapService.CreateDanhGiaLamBaiTap(DanhGiaLamBaiTap);
            return Ok(DanhGiaLamBaiTap);
        }

        [ProducesResponseType(typeof(DanhGiaLamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateDanhGiaLamBaiTap(int id, [FromBody] DanhGiaLamBaiTapDTO DanhGiaLamBaiTapDTO)
        {
            var DanhGiaLamBaiTap = DanhGiaLamBaiTapDTO.ToEntity();
            await _DanhGiaLamBaiTapService.UpdateDanhGiaLamBaiTap(DanhGiaLamBaiTap);
            return Ok(DanhGiaLamBaiTap);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteDanhGiaLamBaiTap(int id)
        {
            await _DanhGiaLamBaiTapService.DeleteDanhGiaLamBaiTap(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("danhgiaalllambaitap"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DanhGiaAllLamBaiTap()
        {
            var result = await _DanhGiaLamBaiTapService.DanhGiaAllLamBaiTap();
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("tonghopdanhgialambaitap"), Authorize]
        public async Task<IActionResult> TongHopDanhGiaLamBaiTap(int hocVienId)
        {
            var result = await _DanhGiaLamBaiTapService.TongHopDanhGiaLamBaiTap(hocVienId);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("tonghopdanhgialambaitapkhoahoc"), Authorize]
        public async Task<IActionResult> TongHopDanhGiaLamBaiTapKhoaHoc(int hocVienId)
        {
            var result = await _DanhGiaLamBaiTapService.TongHopDanhGiaLamBaiTapKhoaHoc(hocVienId);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("tonghopdanhgialambaitapmonhoc"), Authorize]
        public async Task<IActionResult> TongHopDanhGiaLamBaiTapMonHoc(int hocVienId)
        {
            var result = await _DanhGiaLamBaiTapService.TongHopDanhGiaLamBaiTapMonHoc(hocVienId);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("tonghopdanhgialambaitapweek"), Authorize]
        public async Task<IActionResult> TongHopDanhGiaLamBaiTapWeek(int hocVienId)
        {
            var result = await _DanhGiaLamBaiTapService.TongHopDanhGiaLamBaiTapWeek(hocVienId);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("tonghopdanhgialambaitapmonth"), Authorize]
        public async Task<IActionResult> TongHopDanhGiaLamBaiTapMonth(int hocVienId)
        {
            var result = await _DanhGiaLamBaiTapService.TongHopDanhGiaLamBaiTapMonth(hocVienId);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("danhgialambaitapforhocvien"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DanhGiaLamBaiTapForHocVien(int hocVienId)
        {
            var result = await _DanhGiaLamBaiTapService.DanhGiaLamBaiTapForHocVien(hocVienId);
            return Ok(result);
        }
    }

}