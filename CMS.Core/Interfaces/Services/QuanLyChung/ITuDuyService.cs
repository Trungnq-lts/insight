using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface ITuDuyService
    {
        Task<IQueryable<TuDuy>> GetTuDuy(string keywords = null);
        Task<TuDuy> GetTuDuyById(int id);
        Task CreateTuDuy(TuDuy tuDuy);
        Task UpdateTuDuy(TuDuy tuDuy);
        Task DeleteTuDuy(int id);
    }
}
