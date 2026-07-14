using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class PhanViecService : IPhanViecService
    {
        private readonly IRepository<PhanViec> _phanViecRepository;
        private readonly IRepository<ThanhVienDuAn> _thanhVienDuAnRepository;
        public PhanViecService(IRepository<PhanViec> phanViecRepository, IRepository<ThanhVienDuAn> thanhVienDuAnRepository)
        {
            _phanViecRepository = phanViecRepository;
            _thanhVienDuAnRepository = thanhVienDuAnRepository;
        }

        public async Task<ServiceResult> CreatePhanViec(PhanViec phanViec)
        {
            if (_phanViecRepository.TableUntracked.Any(x => x.CongViecId == phanViec.CongViecId
              && x.ThanhVienDuAnId == phanViec.ThanhVienDuAnId))
            {
                return ServiceResult.Failed("thanh vien du an da ton tai");

            }
            await _phanViecRepository.AddAsync(phanViec);
            return ServiceResult.Success;
        }

        public async Task DeletePhanViec(int phanViecId)
        {
            var phanViec = await _phanViecRepository.GetByIdAsync(phanViecId);
            await _phanViecRepository.DeleteAsync(phanViec);
        }

        public IQueryable<PhanViec> GetPhanViecByCongViecId(int congViecId)
        {
            return _phanViecRepository.TableUntracked.Include(x => x.ThanhVienDuAn).ThenInclude(x => x.HocVien)
                .Where(x => x.CongViecId == congViecId).OrderBy(x => x.NgayPhanViec).AsQueryable();
        }

        public IQueryable<PhanViec> GetPhanViecByHocVienAndCongViec(int hocVienId, int congViecId)
        {
            var dSThanhVienDuAn = _thanhVienDuAnRepository.TableUntracked.Where(x => x.HocVienId == hocVienId).ToList();
            List<int?> listThanhVienDuAnId = new List<int?>();
            for (int i = 0; i < dSThanhVienDuAn.Count; i++)
            {
                listThanhVienDuAnId.Add(dSThanhVienDuAn[i].Id);
            }
            return _phanViecRepository.TableUntracked
                .Where(phanViec => listThanhVienDuAnId.Contains(phanViec.ThanhVienDuAnId) && phanViec.CongViecId == congViecId).AsQueryable();
        }
    }
}
