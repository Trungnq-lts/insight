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
    public class KhaNangTuongTacService : IKhaNangTuongTacService
    {
        private readonly IRepository<KhaNangTuongTac> _repo;
        public KhaNangTuongTacService(IRepository<KhaNangTuongTac> repo)
        {
            _repo = repo;
        }
        public async Task CreateTuongTac(KhaNangTuongTac KhaNangTuongTac)
        {
            var existing = await _repo.Table.FirstOrDefaultAsync(x => x.SoDiem == KhaNangTuongTac.SoDiem);

            if (existing != null)
            {
                throw new InvalidOperationException("Số điểm đã tồn tại");
            }
            else
            {
                await _repo.AddAsync(KhaNangTuongTac);
            }
        }

        public async Task DeleteTuongTac(int id)
        {
            var KhaNangTuongTac = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(KhaNangTuongTac);
        }

        public async Task<IQueryable<KhaNangTuongTac>> GetTuongTac(string keywords = null)
        {
            for (int i = 0; i <= 10; i++)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == i);
                if (obj is null)
                {
                    var newKhaNangTuongTac = new KhaNangTuongTac()
                    {
                        TenLoai = $"Điểm {i}",
                        SoDiem = i
                    };
                    _repo.Add(newKhaNangTuongTac);
                }
            }
            if (_repo.TableUntracked.FirstOrDefault(x => x.TenLoai == "Tiêu chuẩn") is null)
            {
                var obj = await _repo.TableUntracked.FirstOrDefaultAsync(x => x.SoDiem == 5);
                if (obj is null)
                {
                    var newKhaNangTuongTac = new KhaNangTuongTac()
                    {
                        TenLoai = "Tiêu chuẩn",
                        SoDiem = 5
                    };
                    _repo.Add(newKhaNangTuongTac);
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

        public async Task<KhaNangTuongTac> GetTuongTacById(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task UpdateTuongTac(KhaNangTuongTac KhaNangTuongTac)
        {
            await _repo.UpdateAsync(KhaNangTuongTac);
        }
    }
}
