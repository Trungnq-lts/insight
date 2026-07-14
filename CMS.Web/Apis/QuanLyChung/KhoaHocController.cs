using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class KhoaHocController : BaseApiController
    {
        private readonly IKhoaHocService _khoaHocService;
        private readonly IUserService _userService;

        public KhoaHocController(IKhoaHocService khoaHocService, IUserService userService)
        {
            _khoaHocService = khoaHocService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<KhoaHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetKhoaHoc(
            [FromQuery] string keywords = null,
            [FromQuery] int? trungTamId = null,
            [FromQuery] bool? hienThiTrongDangKy = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _khoaHocService.GetKhoaHoc(keywords, trungTamId, hienThiTrongDangKy);

            var khoaHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = khoaHoc.TotalCount;
            var khoaHocDTO = khoaHoc.Select(x => new KhoaHocDTO
            {
                Id = x.Id,
                TrungTamId = x.TrungTamId,
                TenKhoa = x.TenKhoa,
                TenMonHoc = x.KhoaMonHoc.OrderBy(y => y.SoThuTu).Select(y => y.MonHoc.TenMon),
                KyHieu = x.KyHieu,
            });
            var result = new PagedResult<KhoaHocDTO>(pagination, khoaHocDTO);
            return Ok(result);

        }

        [ProducesResponseType(typeof(PagedResult<KhoaHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("danhsach"), Authorize]
        public async Task<IActionResult> GetKhoaHocX([FromQuery] string keywords = null, int? trungTamId = null,
            [FromQuery] Pagination pagination = null)
        {
            var lstKhoaHoc = _khoaHocService.GetKhoaHocX(keywords, trungTamId).ToList();
            List<KhoaHocDTO> result = new List<KhoaHocDTO>();
            lstKhoaHoc.ToList().ForEach(x =>
            {
                KhoaHocDTO khoaHoc = KhoaHocDTO.FromEntity(x);
                result.Add(khoaHoc);
            });
            var res = result.Select(x => new KhoaHocDTO
            {
                Id = x.Id,
                TrungTamId = x.TrungTamId,
                TenKhoa = x.TenKhoa,
                TenMonHoc = x.KhoaMonHoc.OrderBy(y => y.SoThuTu).Select(y => y.MonHoc.TenMon),
                KyHieu = x.KyHieu,
            });
            var danhSachKhoa = PagedList.Create(res, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachKhoa.TotalCount;
            var r = new PagedResult<KhoaHocDTO>(pagination, res);
            return Ok(r);

        }

        [ProducesResponseType(typeof(KhoaHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetKhoaHocById(int id)
        {
            var khoaHoc = await _khoaHocService.GetKhoaHocById(id);
            var result = KhoaHocDTO.FromEntity(khoaHoc);
            return Ok(result);
        }
        [ProducesResponseType(typeof(KhoaHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("dangkyhoc/{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetKhoaHocByDangKyHocId(int id)
        {
            var khoaHoc = await _khoaHocService.GetKhoaHocByDangKyHocId(id);
            var result = KhoaHocDTO.FromEntity(khoaHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(KhoaHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateKhoaHoc(KhoaHocDTO khoaHocDTO)
        {
            var khoaHoc = khoaHocDTO.ToEntity();
            await _khoaHocService.CreateKhoaHoc(khoaHoc);
            return Ok(khoaHoc);
        }

        [ProducesResponseType(typeof(KhoaHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateKhoaHoc(int id, [FromBody] KhoaHocDTO khoaHocDTO)
        {
            var khoaHoc = khoaHocDTO.ToEntity();
            await _khoaHocService.UpdateKhoaHoc(khoaHoc);
            return Ok(khoaHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteKhoaHoc(int id)
        {
            await _khoaHocService.DeleteKhoaHoc(id);
            return Ok();
        }

        /// <summary>
        /// TrangNTH - Cá nhân - Lấy thông tin khóa học mà học viên đăng ký
        /// </summary>
        /// <returns>Đối tượng khóa học</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{dangKyHocId}"), Authorize]
        public async Task<IActionResult> GetKhoaHocHocVien(int dangKyHocId)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                KhoaHoc khoaHoc = await _khoaHocService.GetKhoaHocHocVien(hocVien.Id, dangKyHocId);
                var result = KhoaHocDTO.FromEntity(khoaHoc);
                return Ok(result);
            }
            return BadRequest();
        }

    }
}