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
    public class TuDuyService : ITuDuyService
    {
        private readonly IRepository<TuDuy> _repo;
        public TuDuyService(IRepository<TuDuy> repo)
        {
            _repo = repo;
        }
        public async Task CreateTuDuy(TuDuy TuDuy)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == TuDuy.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(TuDuy);
            }
        }

        public async Task DeleteTuDuy(int id)
        {
            var TuDuy = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(TuDuy);
        }

        public async Task<IQueryable<TuDuy>> GetTuDuy(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newTuDuy = new TuDuy()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newTuDuy);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newTuDuy = new TuDuy()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newTuDuy);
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

        public async Task<TuDuy> GetTuDuyById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateTuDuy(TuDuy TuDuy)
        {
            await _repo.UpdateAsync(TuDuy);
        }
    }
}
