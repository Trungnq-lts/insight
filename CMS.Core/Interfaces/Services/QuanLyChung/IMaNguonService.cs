using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IMaNguonService
    {
        Task<IQueryable<MaNguon>> GetMaNguon(string keywords = null);
        Task<MaNguon> GetMaNguonById(int id);
        Task CreateMaNguon(MaNguon maNguon);
        Task UpdateMaNguon(MaNguon maNguon);
        Task DeleteMaNguon(int id);
    }
}
