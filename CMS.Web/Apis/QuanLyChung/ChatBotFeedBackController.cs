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
    public class ChatBotFeedBackController : BaseApiController
    {
        private readonly IChatBotFeedBackService _ChatBotFeedBackService;

        public ChatBotFeedBackController(IChatBotFeedBackService ChatBotFeedBackService)
        {
            _ChatBotFeedBackService = ChatBotFeedBackService;
        }

        [ProducesResponseType(typeof(PagedResult<ChatBotFeedBackDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChatBotFeedBack([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _ChatBotFeedBackService.GetChatBotFeedBack(keywords);
            var ChatBotFeedBack = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = ChatBotFeedBack.TotalCount;
            var result = new PagedResult<ChatBotFeedBackDTO>(pagination, ChatBotFeedBack.Select(ChatBotFeedBackDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChatBotFeedBackDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChatBotFeedBackById(int id)
        {
            var ChatBotFeedBack = await _ChatBotFeedBackService.GetChatBotFeedBackById(id);
            var result = ChatBotFeedBackDTO.FromEntity(ChatBotFeedBack);
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChatBotFeedBackDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateChatBotFeedBack(ChatBotFeedBackDTO ChatBotFeedBackDTO)
        {
            var ChatBotFeedBack = ChatBotFeedBackDTO.ToEntity();
            await _ChatBotFeedBackService.CreateChatBotFeedBack(ChatBotFeedBack);
            return Ok(ChatBotFeedBack);
        }

        [ProducesResponseType(typeof(ChatBotFeedBackDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateChatBotFeedBack(int id, [FromBody] ChatBotFeedBackDTO ChatBotFeedBackDTO)
        {
            var ChatBotFeedBack = ChatBotFeedBackDTO.ToEntity();
            await _ChatBotFeedBackService.UpdateChatBotFeedBack(ChatBotFeedBack);
            return Ok(ChatBotFeedBack);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteChatBotFeedBack(int id)
        {
            await _ChatBotFeedBackService.DeleteChatBotFeedBack(id);
            return Ok();
        }
    }
}