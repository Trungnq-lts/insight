using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis
{
    public class DeThiController : BaseApiController
    {
        private readonly IDeThiService _deThiService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DeThiController(IDeThiService deThiService,
                               UserManager<ApplicationUser> userManager)
        {
            _deThiService = deThiService;
            _userManager = userManager;
        }

        [ProducesResponseType(typeof(PagedResult<DeThiDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetDeThi(
            [FromQuery] string keywords = null,
            [FromQuery] DateTime? tuNgayTao = null,
            [FromQuery] DateTime? denNgayTao = null,
            [FromQuery] int? linhVucThiId = null,
            [FromQuery] int? tuSoBaiNop = null,
            [FromQuery] int? denSoBaiNop = null,
            [FromQuery] bool? daXuatBan = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _deThiService.GetDeThi(keywords, tuNgayTao, denNgayTao, linhVucThiId, tuSoBaiNop, denSoBaiNop, daXuatBan);
            var deThi = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = deThi.TotalCount;
            var deThiDTO = deThi.Select(DeThiDTO.FromEntity);
            var result = new PagedResult<DeThiDTO>(pagination, deThiDTO);
            return Ok(result);
        }

        [ProducesResponseType(typeof(PagedResult<DeThiDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("danhsachdethi"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> GetDanhSachDeThiHocVien(
            [FromQuery] string keywords = null,
            [FromQuery] int? linhVucThiId = null,
            [FromQuery] Pagination pagination = null)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var query = _deThiService.GetDanhSachDeThiHocVien(keywords, user.UserName, linhVucThiId);
            var deThi = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = deThi.TotalCount;
            var deThiDTO = deThi.Select(DeThiDTO.FromEntity);
            var lstDeThi = deThiDTO.ToList();
            lstDeThi.ForEach(x =>
            {
                x.TrangThaiDeThi = _deThiService.CheckTrangThaiDeThiHocVien(x.Id, user.UserName);
            });
            deThiDTO = lstDeThi;
            var result = new PagedResult<DeThiDTO>(pagination, deThiDTO);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}/details"), Authorize]
        public async Task<IActionResult> GetChiTietDeThi(int id)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var roles = await _userManager.GetRolesAsync(user);
            var deThi = await _deThiService.GetChiTietDeThi(id);
            if (deThi == null) return BadRequest(new List<string>() { "Đề thi không tồn tại!" });
            var result = DeThiDTO.FromEntity(deThi);
            result.TrangThaiDeThi = await _deThiService.CheckTrangThaiDeThi(deThi.Id, user.UserName);
            if (roles.IndexOf(Roles.ADMIN) != -1 || roles.IndexOf(Roles.TRO_GIANG) != -1)
                return Ok(result);
            var lstTemp = result.ChiTietDeThi.ToList();
            for (int i = 0; i < lstTemp.Count; i++)
            {
                lstTemp[i].CauHoi.GiaTriDapAn = null;
            }
            result.ChiTietDeThi = lstTemp;
            return Ok(result);
        }
        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}/thongtincaidat"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetThongTinCaiDatDeThi(int id)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var roles = await _userManager.GetRolesAsync(user);
            var deThi = await _deThiService.GetThongTinCaiDatDeThiById(id);
            if (deThi == null) return BadRequest(new List<string>() { "Đề thi không tồn tại!" });
            var result = DeThiDTO.FromEntity(deThi);
            return Ok(result);
        }
        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}/intro"), Authorize]
        public async Task<IActionResult> GetDeThiById(int id)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var deThi = await _deThiService.GetDeThiById(id);
            if (deThi == null) return BadRequest(new List<string>() { "Đề thi không tồn tại!" });
            var result = DeThiDTO.FromEntity(deThi);
            result.TrangThaiDeThi = await _deThiService.CheckTrangThaiDeThi(id, user.UserName);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateDeThi(DeThiDTO deThiDTO)
        {
            var deThi = deThiDTO.ToEntity();
            var result = await _deThiService.CreateDeThi(deThi);
            if (!result.Succeeded) return BadRequest(result.Errors);
            deThi.ChiTietDeThi = null;
            deThi.HienThiDeThi = null;
            deThi.NguonDeThi = null;
            deThi.CauHinhDoKho = null;
            return Ok(deThi);
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("luunhap"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> LuuNhapDeThi(DeThiDTO deThiDTO)
        {
            var deThi = deThiDTO.ToEntity();
            var result = await _deThiService.LuuNhapDeThi(deThi);
            if (!result.Succeeded) return BadRequest(result.Errors);
            deThi.ChiTietDeThi = null;
            deThi.HienThiDeThi = null;
            deThi.NguonDeThi = null;
            deThi.CauHinhDoKho = null;
            return Ok(deThi);
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateDeThi(int id, [FromBody] DeThiDTO deThiDTO)
        {
            var deThi = deThiDTO.ToEntity();
            await _deThiService.UpdateDeThi(deThi);
            deThi.ChiTietDeThi = null;
            deThi.HienThiDeThi = null;
            deThi.NguonDeThi = null;
            deThi.CauHinhDoKho = null;
            return Ok(deThi);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteDeThi(int id)
        {
            await _deThiService.DeleteDeThi(id);
            return Ok();
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("{deThiId}/submit"), Authorize]
        public async Task<IActionResult> UpdateCauTraLoi(int deThiId,
            [FromBody] ChiTietBaiThiDTO cauTraLoiDTO)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var trangThai = await _deThiService.CheckTrangThaiDeThi(deThiId, user.UserName);
            if (trangThai == TrangThaiDeThi.LAM_XONG) return BadRequest(new List<string> { "Đã hết thời gian làm bài, không thể sửa đổi đáp án!" });
            var cauTraLoi = cauTraLoiDTO.ToEntity();
            var res = await _deThiService.UpdateCauTraLoi(deThiId, user.UserName, cauTraLoi);
            if (!res.Succeeded) return BadRequest(res.Errors);
            return Ok();
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("{deThiId}/complete"), Authorize]
        public async Task<IActionResult> NopBaiThi(int deThiId,
            [FromBody] ChiTietBaiThiDTO cauTraLoiDTO)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var trangThai = await _deThiService.CheckTrangThaiDeThi(deThiId, user.UserName);
            if (trangThai == TrangThaiDeThi.LAM_XONG) return BadRequest(new List<string> { "Đã hết thời gian làm bài, không thể sửa đổi đáp án!" });
            var cauTraLoi = cauTraLoiDTO.ToEntity();
            var res = await _deThiService.NopBaiThi(deThiId, user.UserName, cauTraLoi);
            if (!res.Succeeded) return BadRequest(res.Errors);
            return Ok();
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{deThiId}/ketqua"), Authorize]
        public async Task<IActionResult> GetKetQuaDeThi(int deThiId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var ketQua = await _deThiService.GetKetQuaBaiThi(deThiId, user.UserName);
            if (ketQua != null)
            {
                if (ketQua.DaNopBai && !ketQua.DaChamDiem)
                {
                    var chamDiemResult = await _deThiService.ChamDiemBaiThiTuDong(deThiId, user.UserName);
                    if (!chamDiemResult.Succeeded) return BadRequest(chamDiemResult.Errors);
                    ketQua = await _deThiService.GetKetQuaBaiThi(deThiId, user.UserName);
                }
                ketQua.DeThi = null;
            }
            return Ok(BaiThiDTO.FromEntity(ketQua));
        }

        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{deThiId}/ketqua/{taiKhoan}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]

        public async Task<IActionResult> GetKetQuaDeThiHocVien(int deThiId, string taiKhoan)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var ketQua = await _deThiService.GetKetQuaBaiThi(deThiId, taiKhoan);
            if (ketQua != null)
            {
                if (ketQua.DaNopBai && !ketQua.DaChamDiem)
                {
                    var chamDiemResult = await _deThiService.ChamDiemBaiThiTuDong(deThiId, taiKhoan);
                    if (!chamDiemResult.Succeeded) return BadRequest(chamDiemResult.Errors);
                    ketQua = await _deThiService.GetKetQuaBaiThi(deThiId, taiKhoan);
                }
                ketQua.DeThi = null;
            }
            return Ok(BaiThiDTO.FromEntity(ketQua));
        }
        [ProducesResponseType(typeof(DeThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{deThiId}/checkketqua"), Authorize]
        public async Task<IActionResult> CheckBaoKetQua(int deThiId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var ketQua = await _deThiService.GetKetQuaBaiThi(deThiId, user.UserName);
            if (ketQua == null) return BadRequest();
            if (ketQua.DeThi.BaoNgayKetQua && ketQua.DaNopBai && !ketQua.DaChamDiem)
            {
                var chamDiemResult = await _deThiService.ChamDiemBaiThiTuDong(deThiId, user.UserName);
                if (!chamDiemResult.Succeeded) return BadRequest(chamDiemResult.Errors);
                ketQua = await _deThiService.GetKetQuaBaiThi(deThiId, user.UserName);
            }
            var check = await _deThiService.CheckBaoKetQua(deThiId, user.UserName);
            if (check) return Ok(BaiThiDTO.FromEntity(ketQua));
            else return Ok(new BaiThiDTO()
            {
                DaNopBai = ketQua.DaNopBai,
                DaChamDiem = ketQua.DaChamDiem,
                DaBaoKetQua = ketQua.DaBaoKetQua
            });
        }

        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{deThiId}/thoigian"), Authorize]
        public async Task<IActionResult> GetThoiGianLamBaiConLai(int deThiId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null) return Unauthorized();
            var res = await _deThiService.GetThoiGianLamBai(deThiId, user.UserName);
            return Ok(res);
        }

        [ProducesResponseType(typeof(ChiTietBaiThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("chamdiem/{chiTietBaiThiId}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> UpdateDiemCham(int chiTietBaiThiId, [FromBody] ChiTietBaiThiDTO chiTietBaiThiDTO)
        {
            var chiTiet = chiTietBaiThiDTO.ToEntity();
            await _deThiService.UpdateDiemCham(chiTiet);
            chiTiet.BaiThi = null;
            return Ok(chiTiet);
        }

        [ProducesResponseType(typeof(BaiThiDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("baodiem"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> BaoDiemManual([FromBody] BaiThiDTO baiThiDTO)
        {
            baiThiDTO.ChiTietBaiThi = null;
            var baiThi = baiThiDTO.ToEntity();
            await _deThiService.BaoDiemManual(baiThi);
            return Ok();
        }
    }
}