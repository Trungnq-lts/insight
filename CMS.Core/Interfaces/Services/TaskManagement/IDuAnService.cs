using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IDuAnService
    {

        public Task<DuAn> GetDuAnById(int id);
        public Task<ServiceResult> CreateDuAn(DuAn duAn, int hocVienId);
        public Task<ServiceResult> UpdateDuAn(DuAn duAn);
        public Task<ServiceResult> DeleteDuAn(int id);
        public IQueryable<DuAn> GetDuAn(string keywords = null, int? hocVienId = null, DateTime? thoiGianHoatDong = null);
        Task<int> GetSoLuongThanhVien(int id);
    }
}
