using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface ITuHocService
    {
        Task<IQueryable<TuHoc>> GetTuHoc(string keywords = null);
        Task<TuHoc> GetTuHocById(int id);
        Task CreateTuHoc(TuHoc tuHoc);
        Task UpdateTuHoc(TuHoc tuHoc);
        Task DeleteTuHoc(int id);
    }
}
