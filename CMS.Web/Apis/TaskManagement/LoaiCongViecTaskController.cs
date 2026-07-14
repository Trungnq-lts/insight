using CMS.Core.Enums;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis.TaskManagement
{
    public class LoaiCongViecTaskController : BaseApiController
    {
        private readonly ILoaiCongViecService _loaiCongViecService;
        public LoaiCongViecTaskController(ILoaiCongViecService loaiCongViecService)
        {
            _loaiCongViecService = loaiCongViecService;
        }
        [ProducesResponseType(typeof(PagedResult<ApiModels.TaskManagement.LoaiCongViecDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetLoaiCongViec([FromQuery] string keywords = null, [FromQuery] Pagination pagination = null)
        {
            var query = _loaiCongViecService.GetLoaiCongViec(keywords);
            var loaiCongViec = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = loaiCongViec.TotalCount;
            var result = new PagedResult<ApiModels.TaskManagement.LoaiCongViecDTO>(pagination, loaiCongViec.Select(ApiModels.TaskManagement.LoaiCongViecDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(ApiModels.TaskManagement.LoaiCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetLoaiCongViecById(int id)
        {
            var loaiCongViec = await _loaiCongViecService.GetLoaiCongViecById(id);
            var result = ApiModels.TaskManagement.LoaiCongViecDTO.FromEntity(loaiCongViec);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ApiModels.TaskManagement.LoaiCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateLoaiCongViec(ApiModels.TaskManagement.LoaiCongViecDTO loaiCongViecDTO)
        {
            var loaiCongViec = loaiCongViecDTO.ToEntity();
            await _loaiCongViecService.CreateLoaiCongViec(loaiCongViec);
            return Ok(loaiCongViec);
        }
        [ProducesResponseType(typeof(ApiModels.TaskManagement.LoaiCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateLoaiCongViec(int id, [FromBody] ApiModels.TaskManagement.LoaiCongViecDTO loaiCongViecDTO)
        {
            var loaiCongViec = loaiCongViecDTO.ToEntity();
            await _loaiCongViecService.UpdateLoaiCongviec(loaiCongViec);
            return Ok(loaiCongViec);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteLoaiCongViec(int id)
        {
            await _loaiCongViecService.DeleteLoaiCongViec(id);
            return Ok();
        }
    }
}
