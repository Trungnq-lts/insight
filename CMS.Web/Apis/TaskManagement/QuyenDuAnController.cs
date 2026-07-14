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
    public class QuyenDuAnController : BaseApiController
    {
        private readonly IQuyenDuAnService _quyenDuAnService;

        public QuyenDuAnController(IQuyenDuAnService quyenDuAnService)
        {
            _quyenDuAnService = quyenDuAnService;
        }
        [ProducesResponseType(typeof(PagedResult<QuyenDuAnDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetQuyenDuAnByDuAnId([FromQuery] int duAnId,
           [FromQuery] Pagination pagination = null)
        {
            var query = _quyenDuAnService.GetQuyenDuAnByDuAnId(duAnId);
            var quyenDuAn = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = quyenDuAn.TotalCount;
            var result = new PagedResult<QuyenDuAnDTO>(pagination, quyenDuAn.Select(QuyenDuAnDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(QuyenDuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuyenDuAnById(int id)
        {
            var quyenDuAn = await _quyenDuAnService.GetQuyenDuAnById(id);
            var result = QuyenDuAnDTO.FromEntity(quyenDuAn);
            return Ok(result);
        }

        [ProducesResponseType(typeof(QuyenDuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateQuyenDuAn(QuyenDuAnDTO quyenDuAnDTO)
        {
            var quyenDuAn = quyenDuAnDTO.ToEntity();
            var seviceResult = await _quyenDuAnService.CreateQuyenDuAn(quyenDuAn);
            if (!seviceResult.Succeeded)
                return BadRequest(seviceResult.Errors);
            return Ok(quyenDuAnDTO);
        }

        [ProducesResponseType(typeof(QuyenDuAnDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateQuyenDuAn(int id, [FromBody] QuyenDuAnDTO quyenDuAnDTO)
        {
            var quyenDuAn = quyenDuAnDTO.ToEntity();
            var seviceResult = await _quyenDuAnService.UpdateQuyenDuAn(quyenDuAn);
            if (!seviceResult.Succeeded)
                return BadRequest(seviceResult.Errors);
            return Ok(quyenDuAnDTO);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteQuyenDuAn(int id)
        {
            await _quyenDuAnService.DeleteQuyenDuAn(id);
            return Ok();
        }
    }
}
