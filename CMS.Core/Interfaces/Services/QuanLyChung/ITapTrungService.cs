using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface ITapTrungService
    {
        Task<IQueryable<TapTrung>> GetTapTrung(string keywords = null);
        Task<TapTrung> GetTapTrungById(int id);
        Task CreateTapTrung(TapTrung tapTrung);
        Task UpdateTapTrung(TapTrung tapTrung);
        Task DeleteTapTrung(int id);
    }
}
