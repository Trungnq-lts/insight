using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class DiemDanhHocVienController : BaseApiController
    {
        private readonly IDiemDanhHocVienService _diemDanhHocVienService;

        public DiemDanhHocVienController(IDiemDanhHocVienService diemDanhHocVienService)
        {
            _diemDanhHocVienService = diemDanhHocVienService;
        }

        [ProducesResponseType(typeof(PagedResult<DiemDanhHocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDiemDanhHocVien([FromQuery] string keywords = null,
            [FromQuery] DateTime? ngayDiemDanh = null,
            [FromQuery] int? caHoc = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _diemDanhHocVienService.GetDiemDanhHocVien(keywords, ngayDiemDanh, caHoc);
            var diemDanhHocVien = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = diemDanhHocVien.TotalCount;
            var result = new PagedResult<DiemDanhHocVienDTO>(pagination, diemDanhHocVien.Select(DiemDanhHocVienDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(DiemDanhHocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetDiemDanhHocVienById(int id)
        {
            var diemDanhHocVien = await _diemDanhHocVienService.GetDiemDanhHocVienById(id);
            var result = DiemDanhHocVienDTO.FromEntity(diemDanhHocVien);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DiemDanhHocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> CreateDiemDanhHocVien(DiemDanhHocVienDTO diemDanhHocVienDTO)
        {
            var diemDanhHocVien = diemDanhHocVienDTO.ToEntity();
            await _diemDanhHocVienService.CreateDiemDanhHocVien(diemDanhHocVien);
            return Ok(diemDanhHocVien);
        }

        [ProducesResponseType(typeof(DiemDanhHocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> UpdateDiemDanhHocVien(int id, [FromBody] DiemDanhHocVienDTO diemDanhHocVienDTO)
        {
            var diemDanhHocVien = diemDanhHocVienDTO.ToEntity();
            await _diemDanhHocVienService.UpdateDiemDanhHocVien(diemDanhHocVien);
            return Ok(diemDanhHocVien);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> DeleteDiemDanhHocVien(int id)
        {
            await _diemDanhHocVienService.DeleteDiemDanhHocVien(id);
            return Ok();
        }
    }
}