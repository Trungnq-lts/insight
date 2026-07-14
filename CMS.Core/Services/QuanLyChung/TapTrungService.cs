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
    public class TapTrungService : ITapTrungService
    {
        private readonly IRepository<TapTrung> _repo;
        public TapTrungService(IRepository<TapTrung> repo)
        {
            _repo = repo;
        }
        public async Task CreateTapTrung(TapTrung TapTrung)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == TapTrung.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(TapTrung);
            }
        }

        public async Task DeleteTapTrung(int id)
        {
            var TapTrung = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(TapTrung);
        }

        public async Task<IQueryable<TapTrung>> GetTapTrung(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newTapTrung = new TapTrung()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newTapTrung);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newTapTrung = new TapTrung()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newTapTrung);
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

        public async Task<TapTrung> GetTapTrungById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateTapTrung(TapTrung TapTrung)
        {
            await _repo.UpdateAsync(TapTrung);
        }
    }
}
