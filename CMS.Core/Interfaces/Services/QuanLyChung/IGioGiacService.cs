using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IGioGiacService
    {
        Task<IQueryable<GioGiac>> GetGioGiac(string keywords = null);
        Task<GioGiac> GetGioGiacById(int id);
        Task CreateGioGiac(GioGiac gioGiac);
        Task UpdateGioGiac(GioGiac gioGiac);
        Task DeleteGioGiac(int id);
    }
}
