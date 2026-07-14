using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Infrastructure;
using CMS.Web.ApiModels.QuanLyChung;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

namespace CMS.Web.Apis.QuanLyChung
{
    public class VongDauController : BaseApiController
    {
        private readonly IVongDauService _service;
        public VongDauController(IVongDauService service)
        {
            _service = service;
        }
        [ProducesResponseType(typeof(PagedResult<VongDauDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetVongDau([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _service.GetVongDau(keywords);
            var VongDau = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = VongDau.TotalCount;
            var result = new PagedResult<VongDauDTO>(pagination, VongDau.Select(VongDauDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(VongDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetVongDauById(int id)
        {
            var VongDau = await _service.GetVongDauById(id);
            var result = VongDauDTO.FromEntity(VongDau);
            return Ok(result);
        }
        [ProducesResponseType(typeof(VongDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateVongDau(VongDauDTO VongDauDTO)
        {
            var VongDau = VongDauDTO.ToEntity();
            await _service.CreateVongDau(VongDau);
            return Ok(VongDau);
        }

        [ProducesResponseType(typeof(VongDauDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateVongDau(int id, [FromBody] VongDauDTO VongDauDTO)
        {
            var VongDau = VongDauDTO.ToEntity();
            await _service.UpdateVongDau(VongDau);
            return Ok(VongDau);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteVongDau(int id)
        {
            await _service.DeleteVongDau(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("start/{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> StartVongDau(int id)
        {
            await _service.StartVongDau(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("end/{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> EndVongDau(int id)
        {
            await _service.EndVongDau(id);
            return Ok();
        }
    }
}
