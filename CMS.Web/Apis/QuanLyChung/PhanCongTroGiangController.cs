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
    public class PhanCongTroGiangController : BaseApiController
    {
        private readonly IPhanCongTroGiangService _phanCongTroGiangService;
        private readonly IHocVienService _hocVienService;
        private readonly IUserService _userService;

        public PhanCongTroGiangController(IPhanCongTroGiangService phanCongTroGiangService,
            IHocVienService hocVienService,
            IUserService userService)
        {
            _phanCongTroGiangService = phanCongTroGiangService;
            _hocVienService = hocVienService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<PhanCongTroGiangDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetPhanCongTroGiang(
            [FromQuery] string keywords = null,
            [FromQuery] int? troGiangId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _phanCongTroGiangService.GetPhanCongTroGiang(keywords, troGiangId);
            var phanCongTroGiang = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = phanCongTroGiang.TotalCount;
            var phanCongDTOs = phanCongTroGiang.Select(PhanCongTroGiangDTO.FromEntity).ToList();
            foreach (var phanCong in phanCongDTOs)
            {
                phanCong.HocVien.ThongTinHocTap = await _hocVienService.GetThongTinHocTap(phanCong.HocVienId);
            }
            var result = new PagedResult<PhanCongTroGiangDTO>(pagination, phanCongDTOs);
            return Ok(result);
        }



        [ProducesResponseType(typeof(PagedResult<HocVienDiemDanhDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("my-students"), Authorize(Roles = Roles.TRO_GIANG)]
        public async Task<IActionResult> GetDanhSachDiemDanhByTroGiangAsync(
            [FromQuery] string keywords,
            [FromQuery] DateTime ngayDiemDanh,
            [FromQuery] Pagination pagination = null)
        {
            var troGiang = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (troGiang == null) return Unauthorized();
            var query = _phanCongTroGiangService.GetPhanCongHocVienByTroGiang(troGiang.Id, ngayDiemDanh);
            var danhSachHocVienDiemDanh = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachHocVienDiemDanh.TotalCount;

            var hocVienDiemDanhDTOs = danhSachHocVienDiemDanh.Select(HocVienDiemDanhDTO.FromEntity).ToList();
            foreach (var hocVien in hocVienDiemDanhDTOs)
            {
                hocVien.ThongTinHocTap = await _hocVienService.GetThongTinHocTap(hocVien.Id);
            }
            var result = new PagedResult<HocVienDiemDanhDTO>(pagination, hocVienDiemDanhDTOs);
            return Ok(result);
        }

        [ProducesResponseType(typeof(PhanCongTroGiangDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{hocVienId}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetPhanCongTroGiangByHocVienId(int hocVienId)
        {
            var phanCongTroGiang = await _phanCongTroGiangService.GetPhanCongTroGiangByHocVienId(hocVienId);
            var result = PhanCongTroGiangDTO.FromEntity(phanCongTroGiang);
            return Ok(result);
        }

        [ProducesResponseType(typeof(PhanCongTroGiangDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreatePhanCongTroGiang(PhanCongTroGiangDTO phanCongTroGiangDTO)
        {
            var phanCongTroGiang = phanCongTroGiangDTO.ToEntity();
            await _phanCongTroGiangService.CreatePhanCongTroGiang(phanCongTroGiang);
            return Ok(phanCongTroGiang);
        }

        [ProducesResponseType(typeof(PhanCongTroGiangDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdatePhanCongTroGiang(int id, [FromBody] PhanCongTroGiangDTO phanCongTroGiangDTO)
        {
            var phanCongTroGiang = phanCongTroGiangDTO.ToEntity();
            await _phanCongTroGiangService.UpdatePhanCongTroGiang(phanCongTroGiang);
            return Ok(phanCongTroGiang);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeletePhanCongTroGiang(int id)
        {
            await _phanCongTroGiangService.DeletePhanCongTroGiang(id);
            return Ok();
        }
    }
}