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
    public class LopHocController : BaseApiController
    {
        private readonly ILopHocService _lopHocService;

        public LopHocController(ILopHocService lopHocService)
        {
            _lopHocService = lopHocService;
        }

        [ProducesResponseType(typeof(PagedResult<LopHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetLopHoc([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _lopHocService.GetLopHoc(keywords);
            var lopHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lopHoc.TotalCount;
            var result = new PagedResult<LopHocDTO>(pagination, lopHoc.Select(LopHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(LopHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetLopHocById(int id)
        {
            var lopHoc = await _lopHocService.GetLopHocById(id);
            var result = LopHocDTO.FromEntity(lopHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(LopHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateLopHoc(LopHocDTO lopHocDTO)
        {
            var lopHoc = lopHocDTO.ToEntity();
            await _lopHocService.CreateLopHoc(lopHoc);
            return Ok(lopHoc);
        }

        [ProducesResponseType(typeof(LopHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateLopHoc(int id, [FromBody] LopHocDTO lopHocDTO)
        {
            var lopHoc = lopHocDTO.ToEntity();
            await _lopHocService.UpdateLopHoc(lopHoc);
            return Ok(lopHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteLopHoc(int id)
        {
            await _lopHocService.DeleteLopHoc(id);
            return Ok();
        }
    }
}