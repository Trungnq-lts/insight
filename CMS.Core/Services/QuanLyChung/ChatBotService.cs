using CMS.Core.DTOs;
using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Features;
using CMS.Core.Interfaces.Services;
using CMS.Core.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class ChatBotService : IChatBotService
    {
        private readonly IRepository<ChatBot> _ChatBotRepository;
        private readonly IRepository<ChatBotFeedBack> _chatBotFeedBackRepository;
        private readonly IRepository<ConversationData> _conversationDataRepository;
        private readonly IRepository<BaiTap> _baiTapRepository;
        private readonly IRepository<LamBaiTap> _lamBaiTapRepository;
        private readonly IRepository<ChiTietTepLam> _chiTietTepLamRepository;
        private readonly IRepository<ChiTietMonHoc> _chiTietMonHocRepository;
        private readonly IRepository<MonHoc> _monHocRepository;
        private readonly INewtonsoft _newtonsoft;
        public ChatBotService(IRepository<ChatBot> ChatBotRepository,
                               IRepository<ChatBotFeedBack> chatBotFeedBackRepository,
                               INewtonsoft newtonsoft,
                               IRepository<ConversationData> conversationDataRepository,
                               IRepository<BaiTap> baiTapRepository,
                               IRepository<LamBaiTap> lamBaiTapRepository,
                               IRepository<ChiTietTepLam> chiTietTepLamRepository,
                               IRepository<ChiTietMonHoc> chiTietMonHocRepository,
                               IRepository<MonHoc> monHocRepository)
        {
            _ChatBotRepository = ChatBotRepository;
            _chatBotFeedBackRepository = chatBotFeedBackRepository;
            _newtonsoft = newtonsoft;
            _conversationDataRepository = conversationDataRepository;
            _baiTapRepository = baiTapRepository;
            _lamBaiTapRepository = lamBaiTapRepository;
            _chiTietTepLamRepository = chiTietTepLamRepository;
            _chiTietMonHocRepository = chiTietMonHocRepository;
            _monHocRepository = monHocRepository;
        }

        public IQueryable<ChatBot> GetChatBot(string keywords)
        {
            var query = _ChatBotRepository.TableUntracked
                .Include(x => x.HocVien)
                .Where(x => true);

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(ChatBot =>
                        ChatBot.MaChatBot.ToLower().Contains(keywords.ToLower())
                    );
            }
            return query;
        }

        public async Task<ChatBot> GetChatBotById(int id)
        {
            return await _ChatBotRepository.GetByIdAsync(id);
        }
        public async Task CreateChatBot(ChatBot ChatBot)
        {
            await _ChatBotRepository.AddAsync(ChatBot);
        }
        public async Task UpdateChatBot(ChatBot ChatBot)
        {
            await _ChatBotRepository.UpdateAsync(ChatBot);
        }
        public async Task DeleteChatBot(int id)
        {
            var ChatBot = await _ChatBotRepository.GetByIdAsync(id);
            await _ChatBotRepository.DeleteAsync(ChatBot);
        }

        private Data genDataFailed(string maChatBot)
        {
            const string failContent = "The server experienced an error when processing your request. Sorry about that! You can retry your request, or contact us.";
            return new Data()
            {
                Id = Guid.NewGuid().ToString(),
                Content = failContent,
                Machine = true,
                FailedResponding = true,
                Flagged = false,
                ConversationId = maChatBot,
                CreatedAt = DateTime.Now
            };
        }

        public async Task BlockChatBot(int id)
        {
            var ChatBot = await _ChatBotRepository.GetByIdAsync(id);
            ChatBot.TrangThai = (int)TrangThaiChatBot.DA_KHOA;
            await _ChatBotRepository.UpdateAsync(ChatBot);
        }

        public async Task UnBlockChatBot(int id)
        {
            var ChatBot = await _ChatBotRepository.GetByIdAsync(id);
            ChatBot.TrangThai = (int)TrangThaiChatBot.HOAT_DONG;
            await _ChatBotRepository.UpdateAsync(ChatBot);
        }

        public async Task CreateChatBotForHocVien(int idHocVien)
        {
            var ChatBot = new ChatBot()
            {
                MaChatBot = Guid.NewGuid().ToString(),
                HocVienId = idHocVien,
                TrangThai = (int)TrangThaiChatBot.HOAT_DONG,
                SoLuotDaDung = 0,
                NgayTao = DateTime.Now
            };
            await _ChatBotRepository.AddAsync(ChatBot);
        }

        public async Task<Data> SendMessage(int idHocVien, string msg, string msgAdd, bool giuNguCanh)
        {
            var chatBot = await _ChatBotRepository.TableUntracked.FirstOrDefaultAsync(c => c.HocVienId == idHocVien);
            if (chatBot == null)
            {
                throw new Exception("Bad");
            }
            if (chatBot.LanCuoiSuDung.Date != DateTime.Now.Date)
            {
                chatBot.SoLuotDaDung = 0;
            }
            if (chatBot.SoLuotDaDung == 5)
            {
                var conversationData = new ConversationData()
                {
                    hocVienId = idHocVien,
                    Data = genDataFailed(chatBot.MaChatBot)
                };
                await _conversationDataRepository.AddAsync(conversationData);
                return conversationData.Data;
            }
            HttpClient client = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(5)
            };
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {OpenAPTConst.keyOpenAI}");
            List<object> messages = new List<object>();
            if (giuNguCanh)
            {
                var lastTwoMessages = await _conversationDataRepository.TableUntracked.Include(c => c.Data).OrderByDescending(c => c.Data.CreatedAt).Take(2).OrderBy(c => c.Data.CreatedAt).ToListAsync();
                foreach (var item in lastTwoMessages)
                {
                    messages.Add(new
                    {
                        role = item.Data.Machine ? "assistant" : "user",
                        content = item.Data.Content,
                    });
                }
            }
            messages.Add(new
            {
                role = "user",
                content = msg + ".Nói tiếng Việt"
            });
            var content = new
            {
                model = OpenAPTConst.modelOpenAiChat,
                messages,
                temperature = 1,
                max_tokens = 3000,
            };
            string requestBody = _newtonsoft.SerializeObject(content);
            StringContent contentJSON = new StringContent(requestBody, null, "application/json");
            request.Content = contentJSON;
            var conversationDataHocVien = new ConversationData()
            {
                hocVienId = idHocVien,
                Data = new Data()
                {
                    Id = Guid.NewGuid().ToString(),
                    Content = msgAdd,
                    Machine = false,
                    FailedResponding = false,
                    Flagged = false,
                    ConversationId = chatBot.MaChatBot,
                    CreatedAt = DateTime.Now,
                }
            };
            await _conversationDataRepository.AddAsync(conversationDataHocVien);
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                chatBot.SoLuotDaDung += 1;
                chatBot.LanCuoiSuDung = DateTime.Now;
                await _ChatBotRepository.UpdateAsync(chatBot);
                var responseObject = _newtonsoft.DeserializeObject<ResponseOpenAIChat>(await response.Content.ReadAsStringAsync());
                string contentResponse = responseObject.Choices[0].Message.Content;
                var conversationData = new ConversationData()
                {
                    hocVienId = idHocVien,
                    Data = new Data()
                    {
                        Id = Guid.NewGuid().ToString(),
                        Content = contentResponse.Replace("\\n", "\n").Replace("\n\n", "\n"),
                        Machine = true,
                        FailedResponding = false,
                        Flagged = false,
                        ConversationId = chatBot.MaChatBot,
                        CreatedAt = DateTime.Now
                    }
                };
                await _conversationDataRepository.AddAsync(conversationData);
                return conversationData.Data;
            }
            else
            {
                var conversationData = new ConversationData()
                {
                    hocVienId = idHocVien,
                    Data = genDataFailed(chatBot.MaChatBot)
                };
                await _conversationDataRepository.AddAsync(conversationData);
                return conversationData.Data;
            }
        }

        public async Task<Data> BaiTapTuongTu(int idHocVien, SendMessageDTO sendMessageDTO)
        {
            const string msgAdd = "Bài tập tương tự";
            return await SendMessage(idHocVien, GeneratePrompt.genPromptBaiTapTuongTu(sendMessageDTO), msgAdd, false);
        }

        public async Task<Data> KienThucLienQuan(int idHocVien, SendMessageDTO sendMessageDTO)
        {
            const string msgAdd = "Kiến thức liên quan";
            return await SendMessage(idHocVien, GeneratePrompt.genPromptKienThucLienQuan(sendMessageDTO), msgAdd, false);
        }

        public async Task<Data> KiemTraLoi(int idHocVien, SendMessageDTO sendMessageDTO)
        {
            const string msgAdd = "Kiểm tra lỗi";
            return await SendMessage(idHocVien, GeneratePrompt.genPromptKiemTraLoi(sendMessageDTO), msgAdd, false);
        }

        public IQueryable<Data> GetMessage(int idHocVien)
        {
            return _conversationDataRepository.TableUntracked.Where(c => c.hocVienId == idHocVien).Select(c => c.Data);
        }

        public async Task FeedBackMessage(int idHocVien, string cauHoi, string cauTraLoi, int diemDanhGia, string moTa)
        {
            if (!_ChatBotRepository.TableUntracked.Any(c => c.HocVienId == idHocVien))
            {
                throw new Exception("Bad");
            }
            var chatBotId = (await _ChatBotRepository.TableUntracked.FirstOrDefaultAsync(c => c.HocVienId == idHocVien)).Id;
            await _chatBotFeedBackRepository.AddAsync(new ChatBotFeedBack()
            {
                CauHoi = cauHoi,
                CauTraLoi = cauTraLoi,
                DiemDanhGia = diemDanhGia,
                NgayDanhGia = DateTime.Now,
                MoTa = moTa,
                ChatBotId = chatBotId
            });
        }

        public async Task<bool> CheckChatBot(int idHocVien)
        {
            if (!_ChatBotRepository.TableUntracked.Any(c => c.HocVienId == idHocVien))
            {
                return false;
            }
            var chatBot = await _ChatBotRepository.TableUntracked.FirstOrDefaultAsync(c => c.HocVienId == idHocVien);
            if ((chatBot.SoLuotDaDung == 5 && chatBot.LanCuoiSuDung.Date == DateTime.Now.Date) || chatBot.TrangThai == (int)TrangThaiChatBot.DA_KHOA)
            {
                return false;
            }
            return true;
        }

        public bool CheckChatBotExist(int idHocVien)
        {
            return _ChatBotRepository.TableUntracked.Any(c => c.HocVienId == idHocVien);
        }

        public async Task<object> GetThongTinBaiTap(int baiTapId)
        {
            var baiTap = await _baiTapRepository.GetByIdAsync(baiTapId);
            var chiTietmonHoc = await _chiTietMonHocRepository.TableUntracked.FirstOrDefaultAsync(c => c.Id == baiTap.ChiTietMonHocId);
            var monHoc = await _monHocRepository.TableUntracked.FirstOrDefaultAsync(c => c.Id == chiTietmonHoc.MonHocId);
            string baiLam = null;
            var lamBaiTap = await _lamBaiTapRepository.TableUntracked.FirstOrDefaultAsync(c => c.BaiTapId == baiTapId);
            if (lamBaiTap != null)
            {
                var chiTietTeplam = await _chiTietTepLamRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == lamBaiTap.Id);
                baiLam = chiTietTeplam == null ? "" : chiTietTeplam.BaiLam;
            }
            return new SendMessageDTO() { baiTap = baiTap, baiLam = baiLam, chiTietMonHoc = chiTietmonHoc, monHoc = monHoc };
        }
    }
}