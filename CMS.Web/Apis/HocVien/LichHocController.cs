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
    public class LichHocController : BaseApiController
    {
        private readonly ILichHocService _lichHocService;
        private readonly IUserService _userService;

        public LichHocController(ILichHocService lichHocService, IUserService userService)
        {
            _lichHocService = lichHocService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<LichHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLichHoc([FromQuery] string keywords = null, [FromQuery] int? hocVienId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _lichHocService.GetLichHoc(keywords, hocVienId);
            var lichHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lichHoc.TotalCount;
            var result = new PagedResult<LichHocDTO>(pagination, lichHoc.Select(LichHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(PagedResult<LichHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("lichhoccanhan"), Authorize]
        public async Task<IActionResult> GetLichHocCaNhan([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            var query = _lichHocService.GetLichHoc(keywords, hocVien.Id);
            var lichHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lichHoc.TotalCount;
            var result = new PagedResult<LichHocDTO>(pagination, lichHoc.Select(LichHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(LichHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLichHocById(int id)
        {
            var lichHoc = await _lichHocService.GetLichHocById(id);
            var result = LichHocDTO.FromEntity(lichHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(LichHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateLichHoc(LichHocDTO lichHocDTO)
        {
            var lichHoc = lichHocDTO.ToEntity();
            await _lichHocService.CreateLichHoc(lichHoc);
            return Ok(lichHoc);
        }

        [ProducesResponseType(typeof(LichHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateLichHoc(int id, [FromBody] LichHocDTO lichHocDTO)
        {
            var lichHoc = lichHocDTO.ToEntity();
            await _lichHocService.UpdateLichHoc(lichHoc);
            return Ok(lichHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteLichHoc(int id)
        {
            await _lichHocService.DeleteLichHoc(id);
            return Ok();
        }
    }
}