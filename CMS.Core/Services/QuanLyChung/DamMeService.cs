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
    public class DamMeService : IDamMeService
    {
        private readonly IRepository<DamMe> _repo;
        public DamMeService(IRepository<DamMe> repo)
        {
            _repo = repo;
        }
        public async Task CreateDamMe(DamMe damMe)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == damMe.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(damMe);
            }
        }

        public async Task DeleteDamMe(int id)
        {
            var damMe = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(damMe);
        }

        public async Task<IQueryable<DamMe>> GetDamMe(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newDamMe = new DamMe()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newDamMe);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newDamMe = new DamMe()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newDamMe);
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

        public async Task<DamMe> GetDamMeById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateDamMe(DamMe damMe)
        {
            await _repo.UpdateAsync(damMe);
        }
    }
}
