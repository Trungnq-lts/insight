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
    public class TagController : BaseApiController
    {
        private readonly ITagService _tagService;
        public TagController(ITagService tagService)
        {
            _tagService = tagService;
        }
        [ProducesResponseType(typeof(PagedResult<TagDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetTag(
           [FromQuery] string keywords,
           [FromQuery] Pagination pagination = null)
        {
            var query = _tagService.GetTag(keywords);
            var tag = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = tag.TotalCount;
            var result = new PagedResult<TagDTO>(pagination, tag.Select(TagDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(TagDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> CreateTag(TagDTO tagDTO)
        {
            var tag = tagDTO.ToEntity();
            var serviceResult = await _tagService.CreateTag(tag);
            if (!serviceResult.Succeeded)
                return BadRequest(serviceResult.Errors);
            await _tagService.CreateTag(tag);
            return Ok(tag);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            await _tagService.DeleteTag(id);
            return Ok();
        }
        [ProducesResponseType(typeof(TagDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{tenTag}")]
        public async Task<IActionResult> GetTagByTenTag(string tenTag)
        {
            var tag = await _tagService.GetTagByTenTag(tenTag);
            var result = TagDTO.FromEntity(tag);
            return Ok(result);
        }
    }
}
