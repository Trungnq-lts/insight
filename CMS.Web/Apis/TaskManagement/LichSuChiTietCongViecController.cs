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
    public class LichSuChiTietCongViecController : BaseApiController
    {
        private readonly ILichSuChiTietCongViecService _lichSuChiTietCongViecService;
        private readonly ITrangThaiService _trangThaiService;
        private readonly IChiTietCongViecService _chiTietCongViecService;
        private readonly IThanhVienDuAnService _thanhVienDuAnService;
        public LichSuChiTietCongViecController(ILichSuChiTietCongViecService lichSuChiTietCongViecService
            , ITrangThaiService trangThaiService
            , IChiTietCongViecService chiTietCongViecService
            , IThanhVienDuAnService thanhVienDuAnService)
        {
            _lichSuChiTietCongViecService = lichSuChiTietCongViecService;
            _trangThaiService = trangThaiService;
            _chiTietCongViecService = chiTietCongViecService;
            _thanhVienDuAnService = thanhVienDuAnService;
        }
        [ProducesResponseType(typeof(PagedResult<LichSuChiTietCongViecDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetLichSuChiTietCongViec(
            [FromQuery] string keywords = null,
            [FromQuery] int? trangThaiId = null,
            [FromQuery] int? chiTietCongViecId = null,
            [FromQuery] int? thanhVienDuAnId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _lichSuChiTietCongViecService.GetLichSuChiTietCongViec(keywords, trangThaiId, chiTietCongViecId, thanhVienDuAnId);
            var lichSuChiTietCongViec = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lichSuChiTietCongViec.TotalCount;
            var result = new PagedResult<LichSuChiTietCongViecDTO>(pagination, lichSuChiTietCongViec.Select(LichSuChiTietCongViecDTO.FromEntity));
            return Ok(result);

        }
        [ProducesResponseType(typeof(LichSuChiTietCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLichSuChiTietCongViecById(int id)
        {
            var lichSuChiTietCongViec = await _lichSuChiTietCongViecService.GetLichSuChiTietCongViecById(id);
            var result = LichSuChiTietCongViecDTO.FromEntity(lichSuChiTietCongViec);
            return Ok(result);
        }
        [ProducesResponseType(typeof(LichSuChiTietCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateLichSuChiTietCongViec(LichSuChiTietCongViecDTO lichSuChiTietCongViecDTO)
        {
            var lichSuChiTietCongViec = lichSuChiTietCongViecDTO.ToEntity();
            var serviceResult = await _lichSuChiTietCongViecService.CreateLichSuChiTietCongViec(lichSuChiTietCongViec);
            if (!serviceResult.Succeeded)
                return BadRequest(serviceResult.Errors);
            return Ok(lichSuChiTietCongViecDTO);
        }
        [ProducesResponseType(typeof(LichSuChiTietCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateLichSuChiTietCongViec(int id, [FromBody] LichSuChiTietCongViecDTO lichSuChiTietCongViecDTO)
        {
            var lichSuChiTietCongViec = lichSuChiTietCongViecDTO.ToEntity();
            await _lichSuChiTietCongViecService.UpdateLichSuChiTietCongViec(lichSuChiTietCongViec);
            return Ok();

        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteLichSuChiTietCongViec(int id)
        {
            await _lichSuChiTietCongViecService.DeleteLichSuChiTietCongViec(id);
            return Ok();
        }

    }
}
