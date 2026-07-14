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
    public class VideoBaiGiangController : BaseApiController
    {
        private readonly IVideoBaiGiangService _videoBaiGiangService;

        public VideoBaiGiangController(IVideoBaiGiangService videoBaiGiangService)
        {
            _videoBaiGiangService = videoBaiGiangService;
        }

        [ProducesResponseType(typeof(PagedResult<VideoBaiGiangDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetVideoBaiGiang([FromQuery] string keywords = null,
            [FromQuery] HostVideo? defaultHostId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _videoBaiGiangService.GetVideoBaiGiang(keywords, defaultHostId);
            var videoBaiGiang = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = videoBaiGiang.TotalCount;
            var result = new PagedResult<VideoBaiGiangDTO>(pagination, videoBaiGiang.Select(VideoBaiGiangDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(VideoBaiGiangDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetVideoBaiGiangById(int id)
        {
            var videoBaiGiang = await _videoBaiGiangService.GetVideoBaiGiangById(id);
            var result = VideoBaiGiangDTO.FromEntity(videoBaiGiang);
            return Ok(result);
        }

        [ProducesResponseType(typeof(VideoBaiGiangDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateVideoBaiGiang(VideoBaiGiangDTO videoBaiGiangDTO)
        {
            var videoBaiGiang = videoBaiGiangDTO.ToEntity();
            await _videoBaiGiangService.CreateVideoBaiGiang(videoBaiGiang);
            return Ok(VideoBaiGiangDTO.FromEntity(videoBaiGiang));
        }

        [ProducesResponseType(typeof(VideoBaiGiangDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateVideoBaiGiang(int id, [FromBody] VideoBaiGiangDTO videoBaiGiangDTO)
        {
            var videoBaiGiang = videoBaiGiangDTO.ToEntity();
            var serviceResult = await _videoBaiGiangService.UpdateVideoBaiGiang(videoBaiGiang);
            if (!serviceResult.Succeeded)
                return BadRequest(serviceResult.Errors);
            return Ok(VideoBaiGiangDTO.FromEntity(videoBaiGiang));
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteVideoBaiGiang(int id)
        {
            await _videoBaiGiangService.DeleteVideoBaiGiang(id);
            return Ok();
        }
    }
}