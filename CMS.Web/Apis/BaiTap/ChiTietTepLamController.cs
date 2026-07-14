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
    public class ChiTietTepLamController : BaseApiController
    {
        private readonly IChiTietTepLamService _chiTietTepLamService;

        public ChiTietTepLamController(IChiTietTepLamService chiTietTepLamService)
        {
            _chiTietTepLamService = chiTietTepLamService;
        }

        [ProducesResponseType(typeof(PagedResult<ChiTietTepLamDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChiTietTepLam([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _chiTietTepLamService.GetChiTietTepLam(keywords);
            var chiTietTepLam = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = chiTietTepLam.TotalCount;
            var result = new PagedResult<ChiTietTepLamDTO>(pagination, chiTietTepLam.Select(ChiTietTepLamDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChiTietTepLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChiTietTepLamById(int id)
        {
            var chiTietTepLam = await _chiTietTepLamService.GetChiTietTepLamById(id);
            var result = ChiTietTepLamDTO.FromEntity(chiTietTepLam);
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChiTietTepLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateChiTietTepLam(ChiTietTepLamDTO chiTietTepLamDTO)
        {
            var chiTietTepLam = chiTietTepLamDTO.ToEntity();
            await _chiTietTepLamService.CreateChiTietTepLam(chiTietTepLam);
            return Ok(chiTietTepLam);
        }

        [ProducesResponseType(typeof(ChiTietTepLamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateChiTietTepLam(int id, [FromBody] ChiTietTepLamDTO chiTietTepLamDTO)
        {
            var chiTietTepLam = chiTietTepLamDTO.ToEntity();
            await _chiTietTepLamService.UpdateChiTietTepLam(chiTietTepLam);
            return Ok(chiTietTepLam);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteChiTietTepLam(int id)
        {
            await _chiTietTepLamService.DeleteChiTietTepLam(id);
            return Ok();
        }
    }
}