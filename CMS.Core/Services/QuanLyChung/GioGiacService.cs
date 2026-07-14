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
    public class GioGiacService : IGioGiacService
    {
        private readonly IRepository<GioGiac> _repo;
        public GioGiacService(IRepository<GioGiac> repo)
        {
            _repo = repo;
        }
        public async Task CreateGioGiac(GioGiac GioGiac)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == GioGiac.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(GioGiac);
            }
        }

        public async Task DeleteGioGiac(int id)
        {
            var GioGiac = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(GioGiac);
        }

        public async Task<IQueryable<GioGiac>> GetGioGiac(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newGioGiac = new GioGiac()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newGioGiac);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newGioGiac = new GioGiac()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newGioGiac);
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

        public async Task<GioGiac> GetGioGiacById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateGioGiac(GioGiac GioGiac)
        {
            await _repo.UpdateAsync(GioGiac);
        }
    }
}
