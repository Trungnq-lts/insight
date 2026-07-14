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
    public class TuHocService : ITuHocService
    {
        private readonly IRepository<TuHoc> _repo;
        public TuHocService(IRepository<TuHoc> repo)
        {
            _repo = repo;
        }
        public async Task CreateTuHoc(TuHoc TuHoc)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == TuHoc.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(TuHoc);
            }
        }

        public async Task DeleteTuHoc(int id)
        {
            var TuHoc = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(TuHoc);
        }

        public async Task<IQueryable<TuHoc>> GetTuHoc(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newTuHoc = new TuHoc()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newTuHoc);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newTuHoc = new TuHoc()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newTuHoc);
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

        public async Task<TuHoc> GetTuHocById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateTuHoc(TuHoc TuHoc)
        {
            await _repo.UpdateAsync(TuHoc);
        }
    }
}
