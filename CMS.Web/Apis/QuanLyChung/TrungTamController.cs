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
    public class TrungTamController : BaseApiController
    {
        private readonly ITrungTamService _trungTamService;

        public TrungTamController(ITrungTamService trungTamService)
        {
            _trungTamService = trungTamService;
        }

        [ProducesResponseType(typeof(PagedResult<TrungTamDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetTrungTam([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _trungTamService.GetTrungTam(keywords);
            var trungTam = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = trungTam.TotalCount;
            var result = new PagedResult<TrungTamDTO>(pagination, trungTam.Select(TrungTamDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(TrungTamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetTrungTamById(int id)
        {
            var trungTam = await _trungTamService.GetTrungTamById(id);
            var result = TrungTamDTO.FromEntity(trungTam);
            result.TongSoHocVien = await _trungTamService.CountTotalHocVien(id);
            return Ok(result);
        }

        [ProducesResponseType(typeof(TrungTamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateTrungTam(TrungTamDTO trungTamDTO)
        {
            var trungTam = trungTamDTO.ToEntity();
            await _trungTamService.CreateTrungTam(trungTam);
            return Ok(trungTam);
        }

        [ProducesResponseType(typeof(TrungTamDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateTrungTam(int id, [FromBody] TrungTamDTO trungTamDTO)
        {
            var trungTam = trungTamDTO.ToEntity();
            await _trungTamService.UpdateTrungTam(trungTam);
            return Ok(trungTam);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteTrungTam(int id)
        {
            await _trungTamService.DeleteTrungTam(id);
            return Ok();
        }
    }
}