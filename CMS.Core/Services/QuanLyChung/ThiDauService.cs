using CMS.Core.DTOs;
using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Features;
using CMS.Core.Interfaces.Services.QuanLyChung;
using CMS.Core.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CMS.Core.Services.QuanLyChung
{
    public class ThiDauService : IThiDauService
    {
        private readonly string rextesterKey = "2d200529-cf62-45c0-abbe-af8102adde4a";
        private readonly string twoDotMark = ":";
        private readonly string lineBreak = "\n";
        private readonly INewtonsoft _newtonsoft;
        private readonly IRepository<BaiDau> _baiDauRepository;
        private readonly IRepository<CodeMau> _codeMauRepository;
        private readonly IRepository<TestCase> _testCaseRepository;
        private readonly IRepository<BaiLam> _baiLamRepository;
        private readonly IRepository<BaiThiDau> _baiThiDauRepository;
        private readonly IRepository<NgonNguLapTrinh> _ngonNguLapTrinhRepository;
        private readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        private enum LanguageId
        {
            CSharp = 1,
            Javascript = 2
        }

        public ThiDauService(INewtonsoft newtonsoft, IRepository<BaiDau> baiDauRepository, IRepository<CodeMau> codeMauRepository, IRepository<TestCase> testCaseRepository, IRepository<BaiLam> baiLamRepository, IRepository<BaiThiDau> baiThiDauRepository, IRepository<NgonNguLapTrinh> ngonNguLapTrinhRepository)
        {
            _newtonsoft = newtonsoft;
            _baiDauRepository = baiDauRepository;
            _codeMauRepository = codeMauRepository;
            _testCaseRepository = testCaseRepository;
            _baiLamRepository = baiLamRepository;
            _baiThiDauRepository = baiThiDauRepository;
            _ngonNguLapTrinhRepository = ngonNguLapTrinhRepository;
        }

        private string ExtractContent(string input, string marker)
        {
            return input.Replace(marker, string.Empty).Replace(twoDotMark, string.Empty).Trim();
        }

        public async Task<BaiDau> GenBaiThi()
        {
            string[] lstHeadName = new string[] { "Problem Statement", "Introduction", "Input", "Output", "Suggestions", "Theory", "Instructions" };
            BaiDau baiDau = new BaiDau();
            string baiThi = await GenDeBai();
            baiDau.ResultBaiDau = baiThi;
            string[] parts = baiThi.Split('#');
            string debai = string.Empty;
            foreach (string part in parts)
            {
                if (part.Contains(lstHeadName[0]))
                {
                    debai += lineBreak + part.Trim();
                }
                else if (part.Contains(lstHeadName[1]))
                {
                    baiDau.HuongDan = ExtractContent(part, lstHeadName[1]);
                }
                if (part.Contains(lstHeadName[2]))
                {
                    debai += lineBreak + part.Trim();
                }
                if (part.Contains(lstHeadName[3]))
                {
                    debai += lineBreak + part.Trim();
                }
                else if (part.Contains(lstHeadName[4]))
                {
                    baiDau.GoiY = ExtractContent(part, lstHeadName[4]);
                }
                else if (part.Contains(lstHeadName[5]))
                {
                    baiDau.LyThuyet = ExtractContent(part, lstHeadName[5]);
                }
                else if (part.Contains(lstHeadName[6]))
                {
                    baiDau.HuongDan = ExtractContent(part, lstHeadName[6]);
                }
            }
            baiDau.NoiDung = debai;
            baiDau.CapDoBaiDauID = 1;
            baiDau.VongDauID = 5;
            baiDau.SoTestCase = 5;
            await _baiDauRepository.AddAsync(baiDau);
            return baiDau;
        }

        private async Task<string> sendGenContent(object content)
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/completions");
            request.Headers.Add("Authorization", $"Bearer {OpenAPTConst.keyOpenAI}");
            request.Headers.Add("Cookie", OpenAPTConst.cookie);

            string requestBody = _newtonsoft.SerializeObject(content);
            StringContent contentJSON = new StringContent(requestBody, null, "application/json");
            request.Content = contentJSON;
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                ResponseOpenAICompletions responseObject = _newtonsoft.DeserializeObject<ResponseOpenAICompletions>(await response.Content.ReadAsStringAsync());
                string contentResponse = responseObject.Choices[0].Text;
                return contentResponse;
            }
            throw new Exception();
        }

        public async Task<List<CodeMau>> GenCodeMau(int BaiDauId)
        {
            BaiDau baiDau = await _baiDauRepository.GetByIdAsync(BaiDauId);
            string codeMauFullCSharp = await GenCodeMauExtenCSharp(baiDau.NoiDung);
            var lstCodeMau = new List<CodeMau>();

            var codeMauCSharp = new CodeMau()
            {
                NgonNguLapTrinhID = (int)LanguageId.CSharp,
                BaiDauID = baiDau.Id,
                CodeDefault = codeMauFullCSharp
            };
            lstCodeMau.Add(codeMauCSharp);

            string codeMauFullJavaScript = await GenCodeMauExtenJavaScript(baiDau.NoiDung);

            var codeMauJavaScript = new CodeMau()
            {
                NgonNguLapTrinhID = (int)LanguageId.Javascript,
                BaiDauID = baiDau.Id,
                CodeDefault = codeMauFullJavaScript
            };

            lstCodeMau.Add(codeMauJavaScript);
            await _codeMauRepository.AddRangeAsync(lstCodeMau);
            return lstCodeMau;
        }

        public async Task<List<TestCase>> GenUnitTest(int BaiDauId)
        {
            string[] lstHeadName = new string[] { "Input", "Output", "Test case execution time" };
            CodeMau codeMauObj = await _codeMauRepository.TableUntracked.FirstOrDefaultAsync(c => c.BaiDauID == BaiDauId && c.NgonNguLapTrinhID == (int)LanguageId.CSharp);
            BaiDau baiDau = await _baiDauRepository.GetByIdAsync(BaiDauId);
            string testCaseResult = await GenTestCase(codeMauObj.CodeDefault);
            string[] partsTestCase = testCaseResult.Split('@');
            var lstTestCase = new List<TestCase>();
            foreach (string part in partsTestCase)
            {
                if (part.Contains(lstHeadName[0]))
                {
                    TestCase testCase = new TestCase
                    {
                        ThuTu = 0,
                        BaiDauID = baiDau.Id,
                        // Lấy ra Output nằm giữa 2 chuỗi "Output" và "Test case execution time"
                        Output = part.Replace(lineBreak, string.Empty).Split($"{lstHeadName[1]}:")[1].Split($"{lstHeadName[2]}")[0].Trim(),
                        // Lấy ra Output nằm giữa 2 chuỗi "Input" và "Output"
                        Input = part.Replace(lineBreak, string.Empty).Split($"{lstHeadName[0]}:")[1].Split($"{lstHeadName[1]}")[0].Trim(),
                        // Lấy ra Output nằm sau chuỗi "Test case execution time"
                        ThoiGianGioiHan = Convert.ToDouble(part.Split($"{lstHeadName[2]}:")[1].Replace(lineBreak, string.Empty).Replace("seconds", string.Empty).Replace("s", string.Empty).Trim()),
                        CapDoTestCaseID = 1
                    };
                    lstTestCase.Add(testCase);
                }
            }
            await _testCaseRepository.AddRangeAsync(lstTestCase);
            return lstTestCase;
        }

        private async Task<string> GenDeBai()
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Add("Authorization", $"Bearer {OpenAPTConst.keyOpenAI}");

            List<object> messages = new List<object>() {
                        new {
                            role = "user",
                            content = GeneratePrompt.genPromptDeBai()
                        },
                    };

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
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                ResponseOpenAIChat responseObject = _newtonsoft.DeserializeObject<ResponseOpenAIChat>(await response.Content.ReadAsStringAsync());
                string contentResponse = responseObject.Choices[0].Message.Content;
                return contentResponse;
            }
            throw new Exception();
        }

        private async Task<string> GenCodeMauExtenCSharp(string deBai)
        {
            string prompt = GeneratePrompt.genPromptCodeMauCSharp(deBai);
            var content = new
            {
                model = OpenAPTConst.modelOpenAiComplete,
                prompt,
                temperature = 0,
                max_tokens = 3000,
            };

            return await sendGenContent(content);
        }

        private async Task<string> GenCodeMauExtenJavaScript(string deBai)
        {
            string prompt = GeneratePrompt.genPromptCodeMauJavascript(deBai);
            var content = new
            {
                model = OpenAPTConst.modelOpenAiComplete,
                prompt,
                temperature = 0,
                max_tokens = 3000,
            };

            return await sendGenContent(content);
        }

        private async Task<string> GenTestCase(string codeMoDau)
        {
            string prompt = GeneratePrompt.genPromptTestCase(codeMoDau);
            var content = new
            {
                model = OpenAPTConst.modelOpenAiComplete,
                prompt,
                max_tokens = 3000,
                temperature = 0
            };

            return await sendGenContent(content);
        }

        private async Task<CompilationResult> RuncodeExten(string code, int languageChoice)
        {
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://rextester.com/rundotnet/api");
            var content = new
            {
                LanguageChoice = languageChoice,
                Program = code,
                Input = string.Empty,
                CompilerArgs = string.Empty,
                ApiKey = rextesterKey
            };
            string requestBody = _newtonsoft.SerializeObject(content);
            StringContent contentJSON = new StringContent(requestBody, null, "application/json");
            request.Content = contentJSON;
            HttpResponseMessage response = await client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                CompilationResult responseObject = _newtonsoft.DeserializeObject<CompilationResult>(await response.Content.ReadAsStringAsync());
                return responseObject;
            }
            throw new Exception();
        }

        public async Task<CompilationResult> Runcode(RunCodeDTO runCodeDTO)
        {
            if (!await _baiLamRepository.TableUntracked.AnyAsync(c => runCodeDTO.baiThiDauId == runCodeDTO.baiThiDauId && c.DoiThuID == 2))
            {
                await _baiLamRepository.AddAsync(new BaiLam()
                {
                    BaiThiDauID = runCodeDTO.baiThiDauId,
                    DoiThuID = 2,
                    NoiDungCode = runCodeDTO.code,
                    ThoiGianLuuBai = DateTime.Now,
                    SoTestCasePass = 0,
                    TongThoiGianChay = 0,
                    KetQuaBai = 0,
                });
            }
            BaiThiDau baiThiDau = await _baiThiDauRepository.GetByIdAsync(runCodeDTO.baiThiDauId);
            var ngonNguLapTrinhId = (await _ngonNguLapTrinhRepository.TableUntracked.FirstOrDefaultAsync(c => c.LanguageChoice == runCodeDTO.languageChoice)).Id;
            var codeMau = await _codeMauRepository.TableUntracked.FirstOrDefaultAsync(c => c.BaiDauID == baiThiDau.BaiDauID && c.NgonNguLapTrinhID == ngonNguLapTrinhId);
            // Lấy ra đoạn code mặc định nằm giữa 2 chuỗi "//!!!!!!!!!!Start" và "//!!!!!!!!!!End"
            var yourFunction = codeMau.CodeDefault.Split("//!!!!!!!!!!Start")[1].Split("//!!!!!!!!!!End")[0].Trim();
            string result = codeMau.CodeDefault.Replace(yourFunction, runCodeDTO.code);
            return await RuncodeExten(result, runCodeDTO.languageChoice);
        }
    }
}
