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
    public class TocDoService : ITocDoService
    {
        private readonly IRepository<TocDo> _repo;
        public TocDoService(IRepository<TocDo> repo)
        {
            _repo = repo;
        }
        public async Task CreateTocDo(TocDo TocDo)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == TocDo.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(TocDo);
            }
        }

        public async Task DeleteTocDo(int id)
        {
            var TocDo = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(TocDo);
        }

        public async Task<IQueryable<TocDo>> GetTocDo(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newTocDo = new TocDo()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newTocDo);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newTocDo = new TocDo()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newTocDo);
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

        public async Task<TocDo> GetTocDoById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateTocDo(TocDo TocDo)
        {
            await _repo.UpdateAsync(TocDo);
        }
    }
}
