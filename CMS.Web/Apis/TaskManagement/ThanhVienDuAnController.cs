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
    public class ThanhVienDuAnController : BaseApiController
    {
        private readonly IThanhVienDuAnService _thanhVienDuAnService;

        public ThanhVienDuAnController(IThanhVienDuAnService thanhVienDuAnService)
        {
            _thanhVienDuAnService = thanhVienDuAnService;
        }
        [ProducesResponseType(typeof(PagedResult<ThanhVienDuAnDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetThanhVienDuAnByDuAnId([FromQuery] int duAnId,

            [FromQuery] Pagination pagination = null)
        {
            var query = _thanhVienDuAnService.GetThanhVienDuAnByDuAnId(duAnId);
            var thanhVienDuAn = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = thanhVienDuAn.TotalCount;
            var result = new PagedResult<ThanhVienDuAnDTO>(pagination, thanhVienDuAn.Select(ThanhVienDuAnDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(PagedResult<ThanhVienDuAnDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{duAnId}/{hocVienId}")]
        public async Task<IActionResult> GetThanhVienDuAnByDuAnIdAndHocVienId(int duAnId, int hocVienId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _thanhVienDuAnService.GetThanhVienDuAnByDuAnIdAndHocVienId(duAnId, hocVienId);
            var thanhVienDuAn = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = thanhVienDuAn.TotalCount;
            var result = new PagedResult<ThanhVienDuAnDTO>(pagination, thanhVienDuAn.Select(ThanhVienDuAnDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(ThanhVienDuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateThanhVienDuAn(ThanhVienDuAnDTO thanhVienDuAnDTO)
        {
            var thanhVienDuAn = thanhVienDuAnDTO.ToEntity();
            var seviceResult = await _thanhVienDuAnService.CreateThanhVienDuAn(thanhVienDuAn);
            if (!seviceResult.Succeeded)
                return BadRequest(seviceResult.Errors);
            return Ok(thanhVienDuAnDTO);
        }

        [ProducesResponseType(typeof(ThanhVienDuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateThanhVienDuAn(int id, [FromBody] ThanhVienDuAnDTO thanhVienDuAnDTO)
        {
            var thanhVienDuAn = thanhVienDuAnDTO.ToEntity();
            var seviceResult = await _thanhVienDuAnService.UpdateThanhVienDuAn(thanhVienDuAn);
            if (!seviceResult.Succeeded)
                return BadRequest(seviceResult.Errors);
            return Ok(thanhVienDuAnDTO);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteThanhVienDuAn(int id)
        {
            await _thanhVienDuAnService.DeleteThanhVienDuAn(id);
            return Ok();
        }
    }
}
