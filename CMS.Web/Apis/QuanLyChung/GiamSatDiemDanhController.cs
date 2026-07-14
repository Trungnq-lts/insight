using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class GiamSatDiemDanhController : BaseApiController
    {
        private readonly IGiamSatDiemDanhService _giamSatDiemDanhService;

        public GiamSatDiemDanhController(IGiamSatDiemDanhService giamSatDiemDanhService)
        {
            _giamSatDiemDanhService = giamSatDiemDanhService;
        }

        [ProducesResponseType(typeof(PagedResult<GiamSatDiemDanhDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetGiamSatDiemDanh([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _giamSatDiemDanhService.GetGiamSatDiemDanh(keywords);
            var giamSatDiemDanh = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = giamSatDiemDanh.TotalCount;
            var result = new PagedResult<GiamSatDiemDanhDTO>(pagination, giamSatDiemDanh.Select(GiamSatDiemDanhDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(GiamSatDiemDanhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGiamSatDiemDanhById(int id)
        {
            var giamSatDiemDanh = await _giamSatDiemDanhService.GetGiamSatDiemDanhById(id);
            var result = GiamSatDiemDanhDTO.FromEntity(giamSatDiemDanh);
            return Ok(result);
        }

        [ProducesResponseType(typeof(GiamSatDiemDanhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> CreateGiamSatDiemDanh(GiamSatDiemDanhDTO giamSatDiemDanhDTO)
        {
            var giamSatDiemDanh = giamSatDiemDanhDTO.ToEntity();
            await _giamSatDiemDanhService.CreateGiamSatDiemDanh(giamSatDiemDanh);
            return Ok(giamSatDiemDanh);
        }

        [ProducesResponseType(typeof(GiamSatDiemDanhDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGiamSatDiemDanh(int id, [FromBody] GiamSatDiemDanhDTO giamSatDiemDanhDTO)
        {
            var giamSatDiemDanh = giamSatDiemDanhDTO.ToEntity();
            await _giamSatDiemDanhService.UpdateGiamSatDiemDanh(giamSatDiemDanh);
            return Ok(giamSatDiemDanh);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGiamSatDiemDanh(int id)
        {
            await _giamSatDiemDanhService.DeleteGiamSatDiemDanh(id);
            return Ok();
        }
    }
}