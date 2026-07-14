using CMS.Core.DTOs;
using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Features;
using CMS.Core.Interfaces.Services;
using CMS.Core.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CMS.Core.Services.QuanLyChung
{
    public class DanhGiaLamBaiTapService : IDanhGiaLamBaiTapService
    {
        private readonly IRepository<DanhGiaLamBaiTap> _DanhGiaLamBaiTapRepository;
        private readonly IRepository<LamBaiTap> _LamBaiTapRepository;
        private readonly IRepository<DangKyHoc> _DangKyHocRepository;
        private readonly IRepository<KhoaHoc> _KhoaHocRepository;
        private readonly IRepository<MonHoc> _MonHocRepository;
        private readonly IRepository<KhoaMonHoc> _KhoaMonHocRepository;
        private readonly IRepository<ChiTietMonHoc> _ChiTietMonHocRepository;
        private readonly IRepository<BaiTap> _BaiTapRepository;
        private readonly IRepository<ChiTietTepLam> _ChiTietTepLamRepository;
        private readonly IRepository<TienDoHoc> _TienDoHocRepository;
        private readonly INewtonsoft _newtonsoft;
        public DanhGiaLamBaiTapService(IRepository<DanhGiaLamBaiTap> DanhGiaLamBaiTapRepository, IRepository<LamBaiTap> lamBaiTapRepository, IRepository<DangKyHoc> dangKyHocRepository, IRepository<KhoaHoc> khoaHocRepository, IRepository<MonHoc> monHocRepository, IRepository<KhoaMonHoc> khoaMonHocRepository, IRepository<ChiTietMonHoc> chiTietMonHocRepository, IRepository<BaiTap> baiTapRepository, IRepository<ChiTietTepLam> chiTietTepLamRepository, INewtonsoft newtonsoft, IRepository<TienDoHoc> TienDoHocRepository)
        {
            _DanhGiaLamBaiTapRepository = DanhGiaLamBaiTapRepository;
            _LamBaiTapRepository = lamBaiTapRepository;
            _DangKyHocRepository = dangKyHocRepository;
            _KhoaHocRepository = khoaHocRepository;
            _MonHocRepository = monHocRepository;
            _KhoaMonHocRepository = khoaMonHocRepository;
            _ChiTietMonHocRepository = chiTietMonHocRepository;
            _BaiTapRepository = baiTapRepository;
            _ChiTietTepLamRepository = chiTietTepLamRepository;
            _newtonsoft = newtonsoft;
            _TienDoHocRepository = TienDoHocRepository;
        }
        public IQueryable<DanhGiaLamBaiTap> GetDanhGiaLamBaiTap(string keywords = null)
        {
            IQueryable<DanhGiaLamBaiTap> query = _DanhGiaLamBaiTapRepository.TableUntracked;
            if (keywords.HasValue())
            {
                query = query;
            }
            return query;
        }
        public async Task<DanhGiaLamBaiTap> GetDanhGiaLamBaiTapById(int id)
        {
            return await _DanhGiaLamBaiTapRepository.GetByIdAsync(id);
        }
        public async Task CreateDanhGiaLamBaiTap(DanhGiaLamBaiTap DanhGiaLamBaiTap)
        {
            await _DanhGiaLamBaiTapRepository.AddAsync(DanhGiaLamBaiTap);
        }
        public async Task UpdateDanhGiaLamBaiTap(DanhGiaLamBaiTap DanhGiaLamBaiTap)
        {
            await _DanhGiaLamBaiTapRepository.UpdateAsync(DanhGiaLamBaiTap);
        }
        public async Task DeleteDanhGiaLamBaiTap(int id)
        {
            DanhGiaLamBaiTap DanhGiaLamBaiTap = await _DanhGiaLamBaiTapRepository.GetByIdAsync(id);
            await _DanhGiaLamBaiTapRepository.DeleteAsync(DanhGiaLamBaiTap);
        }

        public async Task<object> DanhGiaAllLamBaiTap()
        {
            List<LamBaiTap> lstLamBaiTap = await _LamBaiTapRepository.TableUntracked.ToListAsync();
            return await DanhGiaLamBaiTap(lstLamBaiTap);
        }

        private async Task<object> DanhGiaLamBaiTap(List<LamBaiTap> lstLamBaiTap)
        {
            string[] keywords = { "Logic:", "Algorithmic Thinking:", "User Interaction:", "Error Handling and Exceptions:", "Clarity and Simplicity:", "Relative Performance:", "Summary" };
            int completeCount = 0;
            int failedCount = 0;
            foreach (LamBaiTap item in lstLamBaiTap)
            {
                if (item.DaDanhGia || item.TinhTrang == TinhTrangLamBaiTap.CHUA_LAM)
                {
                    continue;
                }
                try
                {
                    HttpClient client = new HttpClient
                    {
                        Timeout = TimeSpan.FromMinutes(5)
                    };
                    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
                    request.Headers.Add("Authorization", $"Bearer {OpenAPTConst.keyOpenAI}");
                    IQueryable<ChiTietTepLam> lstBaiLam = _ChiTietTepLamRepository.TableUntracked.Where(c => c.LamBaiTapId == item.Id);
                    string deBai = (await _BaiTapRepository.GetByIdAsync(item.BaiTapId)).DeBai;
                    if (lstBaiLam.Count() <= 0)
                    {
                        continue;
                    }
                    List<object> messages = new List<object>() {
                        new {
                            role = "user",
                            content = GeneratePrompt.genPromptDanhGiaLamBaiTap(deBai)
                        },
                    };
                    foreach (ChiTietTepLam submission in lstBaiLam)
                    {
                        messages.Add(new
                        {
                            role = "user",
                            content = submission.BaiLam
                        });
                    }
                    var content = new
                    {
                        model = OpenAPTConst.modelOpenAiChat,
                        messages,
                        temperature = 0,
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
                        string[] parts = Regex.Split(contentResponse, @"\n+");
                        int index = 0;
                        DanhGiaLamBaiTap danhGiaBaiLamResponse = new DanhGiaLamBaiTap
                        {
                            LamBaiTapId = item.Id
                        };
                        foreach (string subItem in parts)
                        {
                            if (keywords.Any(keyword => subItem.Contains(keyword)))
                            {
                                index++;
                                double diemSo = 10;
                                try
                                {
                                    diemSo = Convert.ToDouble(subItem.Split("/10")[0].Split(":")[1].Trim());
                                }
                                catch (Exception)
                                {
                                }
                                switch (index)
                                {
                                    case 1:
                                        danhGiaBaiLamResponse.Logic = diemSo;
                                        break;
                                    case 2:
                                        danhGiaBaiLamResponse.TuDuy = diemSo;
                                        break;
                                    case 3:
                                        danhGiaBaiLamResponse.TuongTacNguoiDung = diemSo;
                                        break;
                                    case 4:
                                        danhGiaBaiLamResponse.XuLyLoi = diemSo;
                                        break;
                                    case 5:
                                        danhGiaBaiLamResponse.SuRoRang = diemSo;
                                        break;
                                    case 6:
                                        danhGiaBaiLamResponse.HieuSuat = diemSo;
                                        break;
                                    case 7:
                                        danhGiaBaiLamResponse.TongKet += "\n" + subItem;
                                        break;
                                    default:
                                        break;
                                }
                            }
                            else
                            {
                                string moTa = "\n" + subItem;
                                switch (index)
                                {
                                    case 1:
                                        danhGiaBaiLamResponse.MoTaLogic += moTa;
                                        break;
                                    case 2:
                                        danhGiaBaiLamResponse.MoTaTuDuy += moTa;
                                        break;
                                    case 3:
                                        danhGiaBaiLamResponse.MoTaTuongTacNguoiDung += moTa;
                                        break;
                                    case 4:
                                        danhGiaBaiLamResponse.MoTaXuLyLoi += moTa;
                                        break;
                                    case 5:
                                        danhGiaBaiLamResponse.MoTaSuRoRang += moTa;
                                        break;
                                    case 6:
                                        danhGiaBaiLamResponse.MoTaHieuSuat += moTa;
                                        break;
                                    case 7:
                                        danhGiaBaiLamResponse.TongKet += moTa;
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                        item.DaDanhGia = true;
                        danhGiaBaiLamResponse.DiemTrungBinh = (danhGiaBaiLamResponse.Logic + danhGiaBaiLamResponse.TuDuy + danhGiaBaiLamResponse.TuongTacNguoiDung + danhGiaBaiLamResponse.XuLyLoi + danhGiaBaiLamResponse.HieuSuat + danhGiaBaiLamResponse.SuRoRang) / 6;
                        danhGiaBaiLamResponse.HocVienId = item.HocVienId;
                        await _DanhGiaLamBaiTapRepository.AddAsync(danhGiaBaiLamResponse);
                        await _LamBaiTapRepository.UpdateAsync(item);
                        completeCount++;
                    }
                    else
                    {
                        failedCount++;
                        await Task.Delay(3000);
                        continue;
                    }
                }
                catch (Exception)
                {
                    failedCount++;
                    continue;
                }
                await Task.Delay(2000);
            }
            return new { completeCount, failedCount };
        }

        public async Task<object> DanhGiaLamBaiTapForHocVien(int hocVienId)
        {
            List<LamBaiTap> lstLamBaiTap = await _LamBaiTapRepository.TableUntracked.Where(c => c.HocVienId == hocVienId).ToListAsync();
            return await DanhGiaLamBaiTap(lstLamBaiTap);
        }

        private TongHopDanhGiaLamBaiTapDTO tongHopDanhGia(List<DanhGiaLamBaiTap> lst)
        {
            const double diemMacDinh = 0.0;
            const int soThapPhan = 2;
            double logic = diemMacDinh;
            double tuDuy = diemMacDinh;
            double tuongTacNguoiDung = diemMacDinh;
            double xuLyLoi = diemMacDinh;
            double hieuSuat = diemMacDinh;
            double suRoRang = diemMacDinh;
            if (lst.Count() > 0)
            {
                logic = Math.Round(lst.Average(c => c.Logic), soThapPhan);
                tuDuy = Math.Round(lst.Average(c => c.TuDuy), soThapPhan);
                tuongTacNguoiDung = Math.Round(lst.Average(c => c.TuongTacNguoiDung), soThapPhan);
                xuLyLoi = Math.Round(lst.Average(c => c.XuLyLoi), soThapPhan);
                hieuSuat = Math.Round(lst.Average(c => c.HieuSuat), soThapPhan);
                suRoRang = Math.Round(lst.Average(c => c.SuRoRang), soThapPhan);
            }
            TongHopDanhGiaLamBaiTapDTO tongHop = new TongHopDanhGiaLamBaiTapDTO
            {
                Logic = logic,
                TuDuy = tuDuy,
                TuongTacNguoiDung = tuongTacNguoiDung,
                XuLyLoi = xuLyLoi,
                HieuSuat = hieuSuat,
                SuRoRang = suRoRang,
            };
            return tongHop;
        }

        public async Task<TongHopDanhGiaLamBaiTapDTO> TongHopDanhGiaLamBaiTap(int hocVienId)
        {
            IQueryable<LamBaiTap> lamBaiTap = _LamBaiTapRepository.TableUntracked.Where(c => c.HocVienId == hocVienId);
            List<DanhGiaLamBaiTap> lst = new List<DanhGiaLamBaiTap>();
            foreach (LamBaiTap subitem in lamBaiTap)
            {
                DanhGiaLamBaiTap obj = await _DanhGiaLamBaiTapRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == subitem.Id);
                if (obj != null)
                {
                    lst.Add(obj);
                }
            }
            return tongHopDanhGia(lst);
        }

        public async Task<List<TongHopDanhGiaLamBaiTapKhoaHocDTO>> TongHopDanhGiaLamBaiTapKhoaHoc(int hocVienId)
        {
            List<TongHopDanhGiaLamBaiTapKhoaHocDTO> result = new List<TongHopDanhGiaLamBaiTapKhoaHocDTO>();
            IQueryable<DangKyHoc> lstKhoaHoc = _DangKyHocRepository.TableUntracked.Where(c => c.HocVienId == hocVienId);
            foreach (DangKyHoc item in lstKhoaHoc)
            {
                IQueryable<LamBaiTap> lamBaiTap = _LamBaiTapRepository.TableUntracked.Where(c => c.DangKyHocId == item.Id && c.HocVienId == hocVienId);
                List<DanhGiaLamBaiTap> lst = new List<DanhGiaLamBaiTap>();
                foreach (LamBaiTap subitem in lamBaiTap)
                {
                    DanhGiaLamBaiTap obj = await _DanhGiaLamBaiTapRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == subitem.Id);
                    if (obj != null)
                    {
                        lst.Add(obj);
                    }
                }
                TongHopDanhGiaLamBaiTapDTO tongHop = tongHopDanhGia(lst);
                result.Add(new TongHopDanhGiaLamBaiTapKhoaHocDTO()
                {
                    KhoaHoc = await _KhoaHocRepository.GetByIdAsync(item.KhoaHocId),
                    TongHopDanhGiaLamBaiTap = tongHop,
                    DangKyHoc = item
                });
            }
            return result;
        }

        public async Task<List<TongHopDanhGiaLamBaiTapMonHocDTO>> TongHopDanhGiaLamBaiTapMonHoc(int hocVienId)
        {
            List<TongHopDanhGiaLamBaiTapMonHocDTO> result = new List<TongHopDanhGiaLamBaiTapMonHocDTO>();
            IQueryable<DangKyHoc> lstKhoaHoc = _DangKyHocRepository.TableUntracked.Where(c => c.HocVienId == hocVienId);
            foreach (DangKyHoc item in lstKhoaHoc)
            {
                IQueryable<KhoaMonHoc> lstKhoaMonHoc = _KhoaMonHocRepository.TableUntracked.Where(c => c.KhoaHocId == item.KhoaHocId).OrderBy(c => c.SoThuTu);
                foreach (KhoaMonHoc khoaMonHoc in lstKhoaMonHoc)
                {
                    List<ChiTietMonHoc> lstChiTietMonHoc = new List<ChiTietMonHoc>();
                    List<BaiTap> lstBaiTap = new List<BaiTap>();
                    lstChiTietMonHoc.AddRange(_ChiTietMonHocRepository.TableUntracked.Where(c => c.MonHocId == khoaMonHoc.MonHocId));
                    foreach (ChiTietMonHoc subitem in lstChiTietMonHoc)
                    {
                        lstBaiTap.AddRange(_BaiTapRepository.TableUntracked.Where(c => c.ChiTietMonHocId == subitem.Id));
                    }
                    List<LamBaiTap> lamBaiTap = new List<LamBaiTap>();
                    foreach (BaiTap subitem in lstBaiTap)
                    {
                        LamBaiTap obj = await _LamBaiTapRepository.TableUntracked.FirstOrDefaultAsync(c => c.BaiTapId == subitem.Id && c.HocVienId == hocVienId);
                        if (obj != null)
                        {
                            lamBaiTap.Add(obj);
                        }
                    }
                    List<DanhGiaLamBaiTap> lst = new List<DanhGiaLamBaiTap>();
                    foreach (LamBaiTap subitem in lamBaiTap)
                    {
                        DanhGiaLamBaiTap obj = await _DanhGiaLamBaiTapRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == subitem.Id);
                        if (obj != null)
                        {
                            lst.Add(obj);
                        }
                    }
                    TongHopDanhGiaLamBaiTapDTO tongHop = tongHopDanhGia(lst);
                    MonHoc monHoc = await _MonHocRepository.GetByIdAsync(khoaMonHoc.MonHocId);
                    TienDoHoc tienDoHoc = await _TienDoHocRepository.TableUntracked.FirstOrDefaultAsync(c => c.HocVienId == hocVienId && c.DangKyHocId == item.Id && c.MonHienTaiId == monHoc.Id);
                    result.Add(new TongHopDanhGiaLamBaiTapMonHocDTO()
                    {
                        KhoaHoc = await _KhoaHocRepository.GetByIdAsync(item.KhoaHocId),
                        TongHopDanhGiaLamBaiTap = tongHop,
                        DangKyHoc = item,
                        MonHoc = monHoc,
                        IsHocXong = tienDoHoc != null && tienDoHoc.HocXong,
                        ThanhTich = tienDoHoc == null ? 0 : tienDoHoc.TyLeThanhTich
                    });
                }
            }
            return result;
        }

        public async Task<List<TongHopDanhGiaLamBaiTapWeekDTO>> TongHopDanhGiaLamBaiTapWeek(int hocVienId)
        {
            List<TongHopDanhGiaLamBaiTapWeekDTO> result = new List<TongHopDanhGiaLamBaiTapWeekDTO>();
            IQueryable<DangKyHoc> lstKhoaHoc = _DangKyHocRepository.TableUntracked.Where(c => c.HocVienId == hocVienId);
            foreach (DangKyHoc item in lstKhoaHoc)
            {
                DateTime start = item.NgayDangKy.Date;
                while (true)
                {
                    if (start.Date >= DateTime.Now.Date)
                    {
                        break;
                    }
                    DateTime end = start.AddDays(7).Date;
                    IQueryable<LamBaiTap> lamBaiTapAll = _LamBaiTapRepository.TableUntracked.Where(c => c.DangKyHocId == item.Id && c.HocVienId == hocVienId);
                    List<LamBaiTap> lamBaiTap = new List<LamBaiTap>();
                    foreach (LamBaiTap subItem in lamBaiTapAll)
                    {
                        ChiTietTepLam chiTietTeplam = await _ChiTietTepLamRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == subItem.Id);
                        if (chiTietTeplam == null)
                        {
                            continue;
                        }
                        if (chiTietTeplam.ThoiGianCapNhat == null)
                        {
                            if (chiTietTeplam.ThoiGianTao.Date >= start && chiTietTeplam.ThoiGianTao.Date <= end)
                            {
                                lamBaiTap.Add(subItem);
                            }
                        }
                        else
                        {
                            if (chiTietTeplam.ThoiGianCapNhat.Date >= start && chiTietTeplam.ThoiGianCapNhat.Date <= end)
                            {
                                lamBaiTap.Add(subItem);
                            }
                        }
                    }
                    List<DanhGiaLamBaiTap> lst = new List<DanhGiaLamBaiTap>();
                    foreach (LamBaiTap subitem in lamBaiTap)
                    {
                        DanhGiaLamBaiTap obj = await _DanhGiaLamBaiTapRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == subitem.Id);
                        if (obj != null)
                        {
                            lst.Add(obj);
                        }
                    }
                    TongHopDanhGiaLamBaiTapDTO tongHop = tongHopDanhGia(lst);
                    result.Add(new TongHopDanhGiaLamBaiTapWeekDTO()
                    {
                        KhoaHoc = await _KhoaHocRepository.GetByIdAsync(item.KhoaHocId),
                        TongHopDanhGiaLamBaiTap = tongHop,
                        DangKyHoc = item,
                        Start = start,
                        End = end,
                    });
                    start = start.Date.AddDays(8);
                }
            }
            return result;
        }

        public async Task<List<TongHopDanhGiaLamBaiTapMonthDTO>> TongHopDanhGiaLamBaiTapMonth(int hocVienId)
        {
            List<TongHopDanhGiaLamBaiTapMonthDTO> result = new List<TongHopDanhGiaLamBaiTapMonthDTO>();
            IQueryable<DangKyHoc> lstKhoaHoc = _DangKyHocRepository.TableUntracked.Where(c => c.HocVienId == hocVienId);
            foreach (DangKyHoc item in lstKhoaHoc)
            {
                DateTime start = item.NgayDangKy.Date;
                while (true)
                {
                    if (start.Date > DateTime.Now.Date)
                    {
                        break;
                    }
                    DateTime nextMonth = start.Month == 12 ? new DateTime(start.Year + 1, 1, 1).Date : new DateTime(start.Year, start.Month + 1, 1).Date;
                    DateTime end = nextMonth.AddDays(-1).Date;
                    if (end.Date > DateTime.Now.Date)
                    {
                        end = DateTime.Now.Date;
                    }
                    IQueryable<LamBaiTap> lamBaiTapAll = _LamBaiTapRepository.TableUntracked.Where(c => c.DangKyHocId == item.Id && c.HocVienId == hocVienId);
                    List<LamBaiTap> lamBaiTap = new List<LamBaiTap>();
                    foreach (LamBaiTap subItem in lamBaiTapAll)
                    {
                        ChiTietTepLam chiTietTeplam = await _ChiTietTepLamRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == subItem.Id);
                        if (chiTietTeplam == null)
                        {
                            continue;
                        }
                        if (chiTietTeplam.ThoiGianCapNhat == null)
                        {
                            if (chiTietTeplam.ThoiGianTao.Date >= start && chiTietTeplam.ThoiGianTao.Date <= end)
                            {
                                lamBaiTap.Add(subItem);
                            }
                        }
                        else
                        {
                            if (chiTietTeplam.ThoiGianCapNhat.Date >= start && chiTietTeplam.ThoiGianCapNhat.Date <= end)
                            {
                                lamBaiTap.Add(subItem);
                            }
                        }
                    }
                    List<DanhGiaLamBaiTap> lst = new List<DanhGiaLamBaiTap>();
                    foreach (LamBaiTap subitem in lamBaiTap)
                    {
                        DanhGiaLamBaiTap obj = await _DanhGiaLamBaiTapRepository.TableUntracked.FirstOrDefaultAsync(c => c.LamBaiTapId == subitem.Id);
                        if (obj != null)
                        {
                            lst.Add(obj);
                        }
                    }
                    TongHopDanhGiaLamBaiTapDTO tongHop = tongHopDanhGia(lst);
                    result.Add(new TongHopDanhGiaLamBaiTapMonthDTO()
                    {
                        KhoaHoc = await _KhoaHocRepository.GetByIdAsync(item.KhoaHocId),
                        TongHopDanhGiaLamBaiTap = tongHop,
                        DangKyHoc = item,
                        Start = start,
                        End = end,
                    });
                    start = end.AddDays(1).Date;
                }
            }
            return result;
        }
    }
}
