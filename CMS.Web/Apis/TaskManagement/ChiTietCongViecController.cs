using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using CMS.Web.ApiModels.TaskManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis.TaskManagement
{
    public class ChiTietCongViecController : BaseApiController
    {
        private readonly IChiTietCongViecService _chiTietCongViecService;
        private readonly IUserService _userService;
        public ChiTietCongViecController(IChiTietCongViecService chiTietCongViecService, IUserService userService)
        {
            _chiTietCongViecService = chiTietCongViecService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<ChiTietCongViecDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetChiTietCongViecByCongViecId(
            [FromQuery] int congViecId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _chiTietCongViecService.GetChiTietCongViecByCongViecId(congViecId);
            var chiTietCongViec = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = chiTietCongViec.TotalCount;
            var result = new PagedResult<ChiTietCongViecDTO>(pagination, chiTietCongViec.Select(ChiTietCongViecDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ChiTietCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> CreateChitietCongViec(ChiTietCongViecDTO chiTietCongViecDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var chiTietCongViec = chiTietCongViecDTO.ToEntity();
            await _chiTietCongViecService.CreateChiTietCongViec(chiTietCongViec, hocVien.Id);
            return Ok(chiTietCongViec);
        }
        [ProducesResponseType(typeof(ChiTietCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize]
        public async Task<IActionResult> UpdateChiTietCongViec(int id, [FromBody] ChiTietCongViecDTO chiTietCongViecDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var chiTietCongViec = chiTietCongViecDTO.ToEntity();
            await _chiTietCongViecService.UpdateChiTietCongViec(chiTietCongViec, hocVien.Id);
            return Ok(chiTietCongViec);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteChiTietCongViec(int id)
        {
            await _chiTietCongViecService.DeleteChiTietCongViec(id);
            return Ok();
        }
    }
}
