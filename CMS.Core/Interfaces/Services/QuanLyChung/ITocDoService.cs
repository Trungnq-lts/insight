using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface ITocDoService
    {
        Task<IQueryable<TocDo>> GetTocDo(string keywords = null);
        Task<TocDo> GetTocDoById(int id);
        Task CreateTocDo(TocDo tocDo);
        Task UpdateTocDo(TocDo tocDo);
        Task DeleteTocDo(int id);
    }
}
