using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Any;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class LamBaiTapController : BaseApiController
    {
        private readonly ILamBaiTapService _lamBaiTapService;
        private readonly IUserService _userService;

        public LamBaiTapController(ILamBaiTapService lamBaiTapService, IUserService userService)
        {
            _lamBaiTapService = lamBaiTapService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<LamBaiTapDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLamBaiTap([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _lamBaiTapService.GetLamBaiTap(keywords);
            var lamBaiTap = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lamBaiTap.TotalCount;
            var result = new PagedResult<LamBaiTapDTO>(pagination, lamBaiTap.Select(LamBaiTapDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(LamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLamBaiTapById(int id)
        {
            var lamBaiTap = await _lamBaiTapService.GetLamBaiTapById(id);
            var result = LamBaiTapDTO.FromEntity(lamBaiTap);
            return Ok(result);
        }

        [ProducesResponseType(typeof(LamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateLamBaiTap(LamBaiTapDTO lamBaiTapDTO)
        {
            var lamBaiTap = lamBaiTapDTO.ToEntity();
            await _lamBaiTapService.CreateLamBaiTap(lamBaiTap);
            return Ok(lamBaiTap);
        }

        [ProducesResponseType(typeof(LamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateLamBaiTap(int id, [FromBody] LamBaiTapDTO lamBaiTapDTO)
        {
            var lamBaiTap = lamBaiTapDTO.ToEntity();
            await _lamBaiTapService.UpdateLamBaiTap(lamBaiTap);
            return Ok(lamBaiTap);
        }
        [ProducesResponseType(typeof(LamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("hocvien/{hocVienId}/khoahoc/{dangKyHocId}/monhoc/{monHocId}/baitap/updateDung"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> UpdateDung(int hocVienId, int dangKyHocId, int monHocId, [FromBody] List<int> danhSachBaiTapId)
        {
            await _lamBaiTapService.UpdateLamBaiTapDung(hocVienId, dangKyHocId, monHocId, danhSachBaiTapId);
            return Ok();
        }

        [ProducesResponseType(typeof(TienDoHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("hocvien/{hocVienId}/khoahoc/{dangKyHocId}/monhoc/{monHocId}/giahan"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GiaHanThoiGianMonHoc(int hocVienId, int dangKyHocId, int monHocId, [FromBody] TienDoHocDTO tienDoHocDTO)
        {
            var tienDoHoc = tienDoHocDTO.ToEntity();
            await _lamBaiTapService.GiaHanThoiGianMonHoc(tienDoHoc);
            return Ok(tienDoHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteLamBaiTap(int id)
        {
            await _lamBaiTapService.DeleteLamBaiTap(id);
            return Ok();
        }

        #region Học viên làm bài tập
        [ProducesResponseType(typeof(AnyType), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("khoahoc/{dangKyHocId}/monhoc/{monHocId}"), Authorize]
        public async Task<IActionResult> UpdateThoiGianBatDauHoc(int dangKyHocId, int monHocId)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var res = await _lamBaiTapService.UpdateThoiGianBatDauHoc(hocVien.Id, dangKyHocId, monHocId);
            if (!res.Succeeded) return BadRequest(res.Errors);
            return Ok();
        }

        [ProducesResponseType(typeof(HocVienLamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("khoahoc/{dangKyHocId}/baitap/{baiTapId}")]
        [Authorize]
        public async Task<IActionResult> GetChiTietBaiTap(int dangKyHocId, int baiTapId)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var baiTap = await _lamBaiTapService.GetChiTietBaiTap(dangKyHocId, baiTapId, hocVien.Id);
            var result = HocVienLamBaiTapDTO.FromEntity(baiTap, false);
            result.BaiTapIdPrev = await _lamBaiTapService.GetBaiTapIdLanCan(baiTapId);
            result.BaiTapIdNext = await _lamBaiTapService.GetBaiTapIdLanCan(baiTapId, false);
            return Ok(result);
        }
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("khoahoc/{dangKyHocId}/baitap/{baiTapId}/tepyeucau/{tepYeuCauId}/baigiaimau")]
        [Authorize]
        public async Task<IActionResult> GetBaiGiaiMau(int dangKyHocId, int baiTapId, int tepYeuCauId)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var baiGiaiMau = await _lamBaiTapService.GetBaiGiaiMau(dangKyHocId, baiTapId, hocVien.Id, tepYeuCauId);
            return Ok(new
            {
                BaiGiaiMau = baiGiaiMau
            });
        }
        [ProducesResponseType(typeof(LamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("khoahoc/{dangKyHocId}/baitap/{baiTapId}/bailam")]
        [Authorize]
        public async Task<IActionResult> GetChiTietBaiLam(int dangKyHocId, int baiTapId)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var lamBaiTap = await _lamBaiTapService.GetChiTietBaiLam(dangKyHocId, baiTapId, hocVien.Id);
            var result = LamBaiTapDTO.FromEntity(lamBaiTap);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ChiTietTepLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("khoahoc/{dangKyHocId}/baitap/{baiTapId}/tepyeucau/{tepYeuCauId}/luunhap")]
        [Authorize]
        public async Task<IActionResult> LuuNhapBaiLam(int dangKyHocId, int baiTapId, int tepYeuCauId, [FromBody] LuuBaiLamDTO luuBaiLam)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var res = await _lamBaiTapService.LuuNhapChiTietTepLam(dangKyHocId, tepYeuCauId, luuBaiLam.NoiDungLam, hocVien.Id, luuBaiLam.MediaFiles.Select(x => x.ToEntity()));
            return Ok(ChiTietTepLamDTO.FromEntity(res));
        }
        [ProducesResponseType(typeof(ChiTietTepLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("khoahoc/{dangKyHocId}/baitap/{baiTapId}/tepyeucau/{tepYeuCauId}/submit")]
        [Authorize]
        public async Task<IActionResult> SubmitBaiLam(int dangKyHocId, int baiTapId, int tepYeuCauId, [FromBody] LuuBaiLamDTO luuBaiLam)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var res = await _lamBaiTapService.SubmitChiTietTepLam(dangKyHocId, tepYeuCauId, luuBaiLam.NoiDungLam, hocVien.Id, luuBaiLam.MediaFiles.Select(x => x.ToEntity()));
            return Ok(ChiTietTepLamDTO.FromEntity(res));
        }
        /// <summary>
        /// trangNTH - lấy danh sách làm bài tập của học viên
        /// </summary>
        /// <param name="monHocId"></param>
        /// <param name="chiTietMonHocId"></param>
        /// <param name="tinhTrang"></param>
        /// <param name="pagination"></param>
        /// <returns>Danh sách làm bài tập học viên</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/khoahoc/{dangKyHocId}/monhoc/{monHocId}"), Authorize]
        public async Task<IActionResult> GetLamBaiTapHocVien(int dangKyHocId, int monHocId,
                                                          [FromQuery] int? chiTietMonHocId = null,
                                                          [FromQuery] int? tinhTrang = null,
                                                          [FromQuery] int? laBatBuoc = null,
                                                          [FromQuery] Pagination pagination = null)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                var query = _lamBaiTapService.GetLamBaiTapHocVien(hocVien.Id, dangKyHocId, monHocId, chiTietMonHocId, tinhTrang, laBatBuoc);
                var lamBaiTap = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
                pagination.TotalItems = lamBaiTap.TotalCount;
                var result = new PagedResult<LamBaiTapDTO>(pagination, lamBaiTap.Select(LamBaiTapDTO.FromEntity));
                return Ok(result);
            }
            return Unauthorized();
        }

        #endregion
        #region Trợ giảng review bài tập
        [ProducesResponseType(typeof(HocVienLamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{hocVienId}/khoahoc/{dangKyHocId}/baitap/{baiTapId}")]
        [Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetChiTietBaiTapHocVien(int hocVienId, int dangKyHocId, int baiTapId)
        {
            //var nhanVien = await _userService.GetNhanVienByUsername(User.Identity.Name);
            var baiTap = await _lamBaiTapService.GetChiTietBaiTap(dangKyHocId, baiTapId, hocVienId);
            var result = HocVienLamBaiTapDTO.FromEntity(baiTap);
            return Ok(result);
        }
        [ProducesResponseType(typeof(LamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{hocVienId}/khoahoc/{dangKyHocId}/baitap/{baiTapId}/bailam")]
        [Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetChiTietBaiLamHocVien(int hocVienId, int dangKyHocId, int baiTapId)
        {
            var lamBaiTap = await _lamBaiTapService.GetChiTietBaiLam(dangKyHocId, baiTapId, hocVienId);
            var result = LamBaiTapDTO.FromEntity(lamBaiTap);
            return Ok(result);
        }
        [ProducesResponseType(typeof(LamBaiTapDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("khoahoc/{dangKyHocId}/baitap/{baiTapId}/tepyeucau/{tepYeuCauId}/review")]
        [Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> ReviewBaiLam(int dangKyHocId, int baiTapId, int tepYeuCauId, [FromBody] ReviewBaiLamDTO reviewBaiLam)
        {
            var troGiang = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (troGiang == null) return BadRequest("Không tìm thấy thông tin trợ giảng");
            await _lamBaiTapService.ReviewChiTietTepLam(reviewBaiLam.ChiTietTepLamId, reviewBaiLam.NhanXet, reviewBaiLam.KetQua, troGiang.Id);
            return Ok();
        }

        /// <summary>
        /// trangNTH - lấy danh sách làm bài tập của học viên
        /// </summary>
        /// <param name="hocVienId"></param>
        /// <param name="monHocId"></param>
        /// <param name="chiTietMonHocId"></param>
        /// <param name="tinhTrang"></param>
        /// <param name="pagination"></param>
        /// <returns>Danh sách làm bài tập học viên</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{hocVienId}/khoahoc/{dangKyHocId}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetGiamSatLamBaiTap(int hocVienId, int dangKyHocId,
                                                          [FromQuery] int monHocId,
                                                          [FromQuery] int? chiTietMonHocId = null,
                                                          [FromQuery] int? tinhTrang = null,
                                                          [FromQuery] int? laBatBuoc = null,
                                                          [FromQuery] Pagination pagination = null)
        {
            var query = _lamBaiTapService.GetLamBaiTapHocVien(hocVienId, dangKyHocId, monHocId, chiTietMonHocId, tinhTrang, laBatBuoc, true);
            var lamBaiTap = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lamBaiTap.TotalCount;
            var result = new PagedResult<LamBaiTapDTO>(pagination, lamBaiTap.Select(LamBaiTapDTO.FromEntity));
            return Ok(result);
        }
        #endregion
    }
}