using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IChiuKhoService
    {
        Task<IQueryable<ChiuKho>> GetChiuKho(string keywords = null);
        Task<ChiuKho> GetChiuKhoById(int id);
        Task CreateChiuKho(ChiuKho chiuKho);
        Task UpdateChiuKho(ChiuKho chiuKho);
        Task DeleteChiuKho(int id);
    }
}
