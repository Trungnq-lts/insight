using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using CMS.Web.ApiModels.TaskManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis.TaskManagement
{
    public class DuAnController : BaseApiController
    {
        private readonly IDuAnService _duAnService;
        private readonly ICongViecService _congViecService;
        private readonly IUserService _userService;
        public DuAnController(IDuAnService duAnService, ICongViecService congViecService, ITrangThaiService trangThaiService
            , IUserService userService)
        {
            _duAnService = duAnService;
            _congViecService = congViecService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<DuAnDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetDuAn(
            [FromQuery] string keywords = null,
            [FromQuery] int? hocVienId = null,
            [FromQuery] DateTime? thoiGianHoatDong = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _duAnService.GetDuAn(keywords, hocVienId, thoiGianHoatDong);
            var duAns = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = duAns.TotalCount;

            var duAnDTOs = duAns.Select(DuAnDTO.FromEntity).ToList();
            foreach (var duAnDTO in duAnDTOs)
            {
                duAnDTO.SoLuongThanhVien = await _duAnService.GetSoLuongThanhVien(duAnDTO.Id);
                var trangThaiDuAns = duAnDTO.TrangThaiDuAn.ToList();
                foreach (var trangThaiDuAn in trangThaiDuAns)
                {
                    trangThaiDuAn.SoLuongCongViec = trangThaiDuAn.TrangThaiId.HasValue ? await _congViecService.GetSoLuongCongViecByTrangThaiIdAndDuAnId(trangThaiDuAn.TrangThaiId.Value, duAnDTO.Id) : 0;
                }
                duAnDTO.TrangThaiDuAn = trangThaiDuAns;
            }
            var result = new PagedResult<DuAnDTO>(pagination, duAnDTOs);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDuAnById(int id)
        {
            var duAn = await _duAnService.GetDuAnById(id);
            var result = DuAnDTO.FromEntity(duAn);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateDuAn(DuAnDTO duAnDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var duAn = duAnDTO.ToEntity();
            var serviceResult = await _duAnService.CreateDuAn(duAn, hocVien.Id);
            if (!serviceResult.Succeeded)
                return BadRequest(serviceResult.Errors);
            return Ok(duAn);
        }

        [ProducesResponseType(typeof(DuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateDuAn(int id, [FromBody] DuAnDTO duAnDTO)
        {
            var duAn = duAnDTO.ToEntity();

            await _duAnService.UpdateDuAn(duAn);
            return Ok(duAn);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteDuAn(int id)
        {
            await _duAnService.DeleteDuAn(id);
            return Ok();
        }
    }
}
