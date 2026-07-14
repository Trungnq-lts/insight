using CMS.Core.Entities;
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
    public class ChiTietMonHocController : BaseApiController
    {
        private readonly IChiTietMonHocService _chiTietMonHocService;
        private readonly IUserService _userService;

        public ChiTietMonHocController(IChiTietMonHocService chiTietMonHocService,
                                       IUserService userService)
        {
            _chiTietMonHocService = chiTietMonHocService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<ChiTietMonHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChiTietMonHoc([FromQuery] string keywords = null, [FromQuery] int? monHocId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _chiTietMonHocService.GetChiTietMonHoc(keywords, monHocId);
            var chiTietMonHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = chiTietMonHoc.TotalCount;
            var result = new PagedResult<ChiTietMonHocDTO>(pagination, chiTietMonHoc.Select(ChiTietMonHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChiTietMonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChiTietMonHocById(int id)
        {
            var chiTietMonHoc = await _chiTietMonHocService.GetChiTietMonHocById(id);
            var result = ChiTietMonHocDTO.FromEntity(chiTietMonHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChiTietMonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateChiTietMonHoc(ChiTietMonHocDTO chiTietMonHocDTO)
        {
            var chiTietMonHoc = chiTietMonHocDTO.ToEntity();
            await _chiTietMonHocService.CreateChiTietMonHoc(chiTietMonHoc);
            chiTietMonHoc.HocLieuChiTietMon = null;
            return Ok(chiTietMonHoc);
        }

        [ProducesResponseType(typeof(ChiTietMonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateChiTietMonHoc(int id, [FromBody] ChiTietMonHocDTO chiTietMonHocDTO)
        {
            var chiTietMonHoc = chiTietMonHocDTO.ToEntity();
            await _chiTietMonHocService.UpdateChiTietMonHoc(chiTietMonHoc);
            chiTietMonHoc.HocLieuChiTietMon = null;
            return Ok(chiTietMonHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteChiTietMonHoc(int id)
        {
            await _chiTietMonHocService.DeleteChiTietMonHoc(id);
            return Ok();
        }

        /// <summary>
        /// TrangNTH - lấy danh sách các chi tiết môn học của học viên
        /// </summary>
        /// <param name="khoaHocId"></param>
        /// <returns>Danh sách các môn học kèm theo thông tin bài làm của học viên</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/khoahoc/{dangKyHocId}/monhoc/{monHocId}"), Authorize]
        public async Task<IActionResult> GetMonHocHocVien(int dangKyHocId, int monHocId)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();

            var lstChiTietMonHocHocVien = _chiTietMonHocService.GetChiTietMonHocHocVien(hocVien.Id, dangKyHocId, monHocId)?.ToList();
            var res = lstChiTietMonHocHocVien.Select(ChiTietMonHocDTO.FromEntity).OrderBy(x => x.SoThuTuHoc);
            return Ok(res);
        }

        /// <summary>
        /// TrangNTH - lấy danh sách các chi tiết môn học của học viên
        /// </summary>
        /// <param name="dangKyHocId"></param>
        /// <param name="monHocId"></param>
        /// <returns>Danh sách các môn học kèm theo thông tin bài làm của học viên</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{hocVienId}/khoahoc/{dangKyHocId}/monhoc/{monHocId}"), Authorize(Roles = Roles.TRO_GIANG)]
        public async Task<IActionResult> GetGiamSatMonHoc(int hocVienId, int dangKyHocId, int monHocId)
        {
            var lstChiTietMonHocHocVien = _chiTietMonHocService.GetChiTietMonHocHocVien(hocVienId, dangKyHocId, monHocId)?.ToList();
            var res = lstChiTietMonHocHocVien.Select(ChiTietMonHocDTO.FromEntity).OrderBy(x => x.SoThuTuHoc);
            return Ok(res);
        }
    }
}