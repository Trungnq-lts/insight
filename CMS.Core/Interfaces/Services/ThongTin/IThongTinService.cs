using CMS.Core.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IThongTinService
    {
        public IQueryable<ThongTin> GetThongTin(string keyword, int? mucThongTinId = null);
        public IQueryable<ThongTin> GetAllThongTin(string keyword, int? mucThongTinId = null);
        public IQueryable<ThongTin> GetThongTinNoiBat();
        public IQueryable<ThongTin> GetThongTinThongBao();
        public Task<ThongTin> GetThongTinById(int id);
        public Task CreateThongTin(ThongTin thongTin, int? hocVienId = null);
        public Task<ThongTin> UpdateThongTin(ThongTin thongTin);
        public Task DeleteThongTin(int id);
        public Task DeleteThongTinByHocVienId(int hocVienId);
        public static string GetPrettyDate(DateTime ngayDang) { return null; }
        public int CountBinhLuan(int thongTinId);
    }
}