using CMS.Core.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface ILichSuTruyCapService
    {
        public IQueryable<LichSuTruyCap> GetLichSuTruyCap(string keywords, int? hocVienId = null, DateTime? ngay = null);
        public Task<LichSuTruyCap> GetLichSuTruyCapById(int id);
        public Task<LichSuTruyCap> CreateLichSuTruyCap(LichSuTruyCap lichSuTruyCap);
        public Task<LichSuTruyCap> UpdateLichSuTruyCap(LichSuTruyCap lichSuTruyCap);
        public Task DeleteLichSuTruyCap(int id);
    }
}