using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.QuanLyChung;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Services.QuanLyChung
{
    public class ChiuKhoService : IChiuKhoService
    {
        private readonly IRepository<ChiuKho> _repo;
        public ChiuKhoService(IRepository<ChiuKho> repo)
        {
            _repo = repo;
        }
        public async Task CreateChiuKho(ChiuKho ChiuKho)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == ChiuKho.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(ChiuKho);
            }
        }

        public async Task DeleteChiuKho(int id)
        {
            var ChiuKho = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(ChiuKho);
        }

        public async Task<IQueryable<ChiuKho>> GetChiuKho(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newChiuKho = new ChiuKho()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newChiuKho);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newChiuKho = new ChiuKho()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newChiuKho);
                }
                else
                {
                    obj.TenLoai = "Tiêu chuẩn";
                    await _repo.UpdateAsync(obj);
                }
            }
            var query = _repo.TableUntracked
               .Include(x => x.DanhGiaHocVien)
               .ThenInclude(x => x.hocVien)
               .Where(x => true);
            if (keywords.HasValue())
            {
                query = query
                  .Where(chiuKho =>
                      chiuKho.TenLoai.Contains(keywords)
                  );
            }
            return query;
        }

        public async Task<ChiuKho> GetChiuKhoById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateChiuKho(ChiuKho ChiuKho)
        {
            await _repo.UpdateAsync(ChiuKho);
        }
    }
}
