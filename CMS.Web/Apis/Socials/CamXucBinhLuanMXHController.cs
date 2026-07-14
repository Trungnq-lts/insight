using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class CamXucBinhLuanMXHController : BaseApiController
    {
        private readonly ICamXucBinhLuanMXHService _camXucBinhLuanMXHService;

        public CamXucBinhLuanMXHController(ICamXucBinhLuanMXHService camXucBinhLuanMXHService)
        {
            _camXucBinhLuanMXHService = camXucBinhLuanMXHService;
        }

        [ProducesResponseType(typeof(PagedResult<CamXucBinhLuanMXHDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetCamXucBinhLuanMXH([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _camXucBinhLuanMXHService.GetCamXucBinhLuanMXH(keywords);
            var camXucBinhLuanMXH = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = camXucBinhLuanMXH.TotalCount;
            var result = new PagedResult<CamXucBinhLuanMXHDTO>(pagination, camXucBinhLuanMXH.Select(CamXucBinhLuanMXHDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(CamXucBinhLuanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCamXucBinhLuanMXHById(int id)
        {
            var camXucBinhLuanMXH = await _camXucBinhLuanMXHService.GetCamXucBinhLuanMXHById(id);
            var result = CamXucBinhLuanMXHDTO.FromEntity(camXucBinhLuanMXH);
            return Ok(result);
        }

        [ProducesResponseType(typeof(CamXucBinhLuanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> CreateCamXucBinhLuanMXH(CamXucBinhLuanMXHDTO camXucBinhLuanMXHDTO)
        {
            var camXucBinhLuanMXH = camXucBinhLuanMXHDTO.ToEntity();
            await _camXucBinhLuanMXHService.CreateCamXucBinhLuanMXH(camXucBinhLuanMXH);
            return Ok(camXucBinhLuanMXH);
        }

        [ProducesResponseType(typeof(CamXucBinhLuanMXHDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCamXucBinhLuanMXH(int id, [FromBody] CamXucBinhLuanMXHDTO camXucBinhLuanMXHDTO)
        {
            var camXucBinhLuanMXH = camXucBinhLuanMXHDTO.ToEntity();
            await _camXucBinhLuanMXHService.UpdateCamXucBinhLuanMXH(camXucBinhLuanMXH);
            return Ok(camXucBinhLuanMXH);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCamXucBinhLuanMXH(int id)
        {
            await _camXucBinhLuanMXHService.DeleteCamXucBinhLuanMXH(id);
            return Ok();
        }
    }
}