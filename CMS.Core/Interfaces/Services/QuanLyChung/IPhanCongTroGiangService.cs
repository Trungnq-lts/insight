using CMS.Core.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IPhanCongTroGiangService
    {
        public IQueryable<PhanCongTroGiang> GetPhanCongTroGiang(string keywords, int? troGiangId = null);
        public Task<PhanCongTroGiang> GetPhanCongTroGiangByHocVienId(int hocVienId);
        public IQueryable<HocVien> GetPhanCongHocVienByTroGiang(int troGiangId, DateTime ngayDiemDanh);
        public Task CreatePhanCongTroGiang(PhanCongTroGiang phanCongTroGiang);
        public Task UpdatePhanCongTroGiang(PhanCongTroGiang phanCongTroGiang);
        public Task DeletePhanCongTroGiang(int id);
        public Task DeletePhanCongTroGiangByHocVienId(int hocVienId);
    }
}