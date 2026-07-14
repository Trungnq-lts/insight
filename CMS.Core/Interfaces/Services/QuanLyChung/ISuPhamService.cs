using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface ISuPhamService
    {
        Task<IQueryable<SuPham>> GetSuPham(string keywords = null);
        Task<SuPham> GetSuPhamById(int id);
        Task CreateSuPham(SuPham suPham);
        Task UpdateSuPham(SuPham suPham);
        Task DeleteSuPham(int id);
    }
}
