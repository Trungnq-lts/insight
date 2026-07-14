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
    public class HopTacService : IHopTacService
    {
        private readonly IRepository<HopTac> _repo;
        public HopTacService(IRepository<HopTac> repo)
        {
            _repo = repo;
        }
        public async Task CreateHopTac(HopTac HopTac)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == HopTac.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(HopTac);
            }
        }

        public async Task DeleteHopTac(int id)
        {
            var HopTac = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(HopTac);
        }

        public async Task<IQueryable<HopTac>> GetHopTac(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newHopTac = new HopTac()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newHopTac);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newHopTac = new HopTac()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newHopTac);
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

        public async Task<HopTac> GetHopTacById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateHopTac(HopTac HopTac)
        {
            await _repo.UpdateAsync(HopTac);
        }
    }
}
