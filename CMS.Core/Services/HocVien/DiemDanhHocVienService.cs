using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class DiemDanhHocVienService : IDiemDanhHocVienService
    {
        private readonly IRepository<DiemDanhHocVien> _diemDanhHocVienRepository;
        public DiemDanhHocVienService(IRepository<DiemDanhHocVien> diemDanhHocVienRepository)
        {
            _diemDanhHocVienRepository = diemDanhHocVienRepository;
        }
        public IQueryable<DiemDanhHocVien> GetDiemDanhHocVien(string keywords, DateTime? ngayDiemDanh = null, int? caHoc = null)
        {
            var query = _diemDanhHocVienRepository.TableUntracked
                                                  .Include(x => x.LichHoc)
                                                  .ThenInclude(x => x.HocVien)
                                                  .AsNoTracking();

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query.Where(x => x.LichHoc.HocVien.HoTen.ToLower().Contains(keywords.ToLower()));
            }
            if (ngayDiemDanh.HasValue)
            {
                query = query.Where(x => x.ThoiGianDiemDanh.Value.Date == ngayDiemDanh.Value.Date);
            }
            if (caHoc.HasValue)
            {
                query = query.Where(x => x.CaHoc == (CaHoc)caHoc.Value);
            }
            return query.OrderBy(x => x.NguoiTaoId).ThenBy(x => x.CaHoc).Include(x => x.NguoiTao).AsNoTracking();
        }
        public async Task<DiemDanhHocVien> GetDiemDanhHocVienById(int id)
        {
            return await _diemDanhHocVienRepository.GetByIdAsync(id);
        }
        public async Task CreateDiemDanhHocVien(DiemDanhHocVien diemDanhHocVien)
        {
            await _diemDanhHocVienRepository.AddAsync(diemDanhHocVien);
        }
        public async Task UpdateDiemDanhHocVien(DiemDanhHocVien diemDanhHocVien)
        {
            await _diemDanhHocVienRepository.UpdateAsync(diemDanhHocVien);
        }
        public async Task DeleteDiemDanhHocVien(int id)
        {
            var diemDanhHocVien = await _diemDanhHocVienRepository.GetByIdAsync(id);
            await _diemDanhHocVienRepository.DeleteAsync(diemDanhHocVien);
        }
    }
}