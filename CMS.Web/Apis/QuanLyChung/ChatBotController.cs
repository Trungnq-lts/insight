using CMS.Core.DTOs;
using CMS.Core.Entities;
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
    public class ChatBotController : BaseApiController
    {
        private readonly IChatBotService _ChatBotService;

        public ChatBotController(IChatBotService ChatBotService)
        {
            _ChatBotService = ChatBotService;
        }

        [ProducesResponseType(typeof(PagedResult<ChatBotDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChatBot([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _ChatBotService.GetChatBot(keywords);
            var ChatBot = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = ChatBot.TotalCount;
            var chatBotDTO = ChatBot.Select(x => new ChatBotDTO
            {
                Id = x.Id,
                MaChatBot = x.MaChatBot,
                HocVienId = x.HocVienId,
                TrangThai = x.TrangThai,
                SoLuotDaDung = x.SoLuotDaDung,
                NgayTao = x.NgayTao,
                HocVien = HocVienDTO.FromEntity(x.HocVien),
            });
            var result = new PagedResult<ChatBotDTO>(pagination, chatBotDTO);
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChatBotDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetChatBotById(int id)
        {
            var ChatBot = await _ChatBotService.GetChatBotById(id);
            var result = ChatBotDTO.FromEntity(ChatBot);
            return Ok(result);
        }

        [ProducesResponseType(typeof(ChatBotDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateChatBot(ChatBotDTO ChatBotDTO)
        {
            var ChatBot = ChatBotDTO.ToEntity();
            await _ChatBotService.CreateChatBot(ChatBot);
            return Ok(ChatBot);
        }

        [ProducesResponseType(typeof(ChatBotDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateChatBot(int id, [FromBody] ChatBotDTO ChatBotDTO)
        {
            var ChatBot = ChatBotDTO.ToEntity();
            await _ChatBotService.UpdateChatBot(ChatBot);
            return Ok(ChatBot);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteChatBot(int id)
        {
            await _ChatBotService.DeleteChatBot(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("block/{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> BlockChatBot(int id)
        {
            await _ChatBotService.BlockChatBot(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("unblock/{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UnBlockChatBot(int id)
        {
            await _ChatBotService.UnBlockChatBot(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("createchatbotforhocvien/{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateChatBotForHocVien(int id)
        {
            await _ChatBotService.CreateChatBotForHocVien(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("sendmessages"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> SendMessage(int idHocVien, string msg)
        {
            var answer = await _ChatBotService.SendMessage(idHocVien, msg, msg, true);
            return Ok(answer);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getmessages"), Authorize(Roles = Roles.HOC_VIEN)]
        public IActionResult GetMessage(int idHocVien)
        {
            var answer = _ChatBotService.GetMessage(idHocVien);
            return Ok(answer);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("feedbackmessages"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> FeedBackMessage(int idHocVien, string cauHoi, string cauTraLoi, int diemDanhGia, string moTa)
        {
            await _ChatBotService.FeedBackMessage(idHocVien, cauHoi, cauTraLoi, diemDanhGia, moTa);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("checkchatbot"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> CheckChatBot(int idHocVien)
        {
            var result = await _ChatBotService.CheckChatBot(idHocVien);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("checkchatbotexist"), Authorize(Roles = Roles.HOC_VIEN)]
        public IActionResult CheckChatBotExist(int idHocVien)
        {
            var result = _ChatBotService.CheckChatBotExist(idHocVien);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getthongtinbaitap"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> GetThongTinBaiTap(int baiTapId)
        {
            var result = await _ChatBotService.GetThongTinBaiTap(baiTapId);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("baitaptuongtu"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> BaiTapTuongTu(int idHocVien, SendMessageDTO sendMessageDTO)
        {
            var result = await _ChatBotService.BaiTapTuongTu(idHocVien, sendMessageDTO);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("kienthuclienquan"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> KienThucLienQuan(int idHocVien, SendMessageDTO sendMessageDTO)
        {
            var result = await _ChatBotService.KienThucLienQuan(idHocVien, sendMessageDTO);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("kiemtraloi"), Authorize(Roles = Roles.HOC_VIEN)]
        public async Task<IActionResult> KiemTraLoi(int idHocVien, SendMessageDTO sendMessageDTO)
        {
            var result = await _ChatBotService.KiemTraLoi(idHocVien, sendMessageDTO);
            return Ok(result);
        }
    }
}