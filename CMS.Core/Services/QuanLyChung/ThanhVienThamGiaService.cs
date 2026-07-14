using CMS.Core.Entities;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.QuanLyChung;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services
{
    public class ThanhVienThamGiaService : IThanhVienThamGiaTournament
    {
        private readonly IRepository<DoiThu> _doiThuRepository;
        public ThanhVienThamGiaService(IRepository<DoiThu> doiThuRepository)
        {
            _doiThuRepository = doiThuRepository;
        }
        public IQueryable<DoiThu> GetPageThanhVienThamGia(string? keywords, int? tournaMentId)
        {
            var query = _doiThuRepository.TableUntracked
            .Include(x => x.HocVien)
            .Include(x => x.DuVongDau)
            .ThenInclude(x => x.VongDau)
            .ThenInclude(x => x.GiaiDau)
            .Where(x => x.DuVongDau.Any(y => y.VongDau.GiaiDau.Id == tournaMentId));
            if (!string.IsNullOrEmpty(keywords))
            {
                keywords = keywords.ToLower();
                query = query
                    .Where(x =>
                        x.HocVien.HoTen.ToLower().Contains(keywords)
                        || x.HocVien.Sdt.ToLower().Contains(keywords)
                        || x.HocVien.Email.ToLower().Contains(keywords)
                        || x.HocVien.Account.ToLower().Contains(keywords)
                    );
            }
            query = query.Select(x => new DoiThu
            {
                Id = x.Id,
                NguoiDungID = x.NguoiDungID,
                DangKyThiDau = x.DangKyThiDau,
                EloRank = x.EloRank,
                HocVien = x.HocVien,
                SoEloHienTai = x.SoEloHienTai
            });
            return query;
        }
    }
}
