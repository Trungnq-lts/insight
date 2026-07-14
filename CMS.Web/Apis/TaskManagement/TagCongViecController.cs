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
    public class TagCongViecController : BaseApiController
    {
        private readonly ITagCongViecService _tagCongViecService;
        public TagCongViecController(ITagCongViecService tagCongViecService)
        {
            _tagCongViecService = tagCongViecService;
        }
        [ProducesResponseType(typeof(PagedResult<TagCongViecDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetTagCongViec(
           [FromQuery] int? tagId = null,
           [FromQuery] int? congViecId = null,
           [FromQuery] Pagination pagination = null)
        {
            var query = _tagCongViecService.GetTagCongViec(congViecId, tagId);
            var tagCongViec = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tagCongViec.TotalCount;
            var result = new PagedResult<TagCongViecDTO>(pagination, tagCongViec.Select(TagCongViecDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(TagCongViecDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> CreateTagCongViec(TagCongViecDTO tagCongViecDTO)
        {
            var tagCongViec = tagCongViecDTO.ToEntity();
            var serviceResult = await _tagCongViecService.CreateTagCongViec(tagCongViec);
            if (!serviceResult.Succeeded)
                return BadRequest(serviceResult.Errors);
            await _tagCongViecService.CreateTagCongViec(tagCongViec);
            return Ok(tagCongViec);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTagCongViec(int id)
        {
            await _tagCongViecService.DeleteTagCongViec(id);
            return Ok();
        }
    }
}
