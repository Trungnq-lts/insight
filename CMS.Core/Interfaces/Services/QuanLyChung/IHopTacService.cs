using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IHopTacService
    {
        Task<IQueryable<HopTac>> GetHopTac(string keywords = null);
        Task<HopTac> GetHopTacById(int id);
        Task CreateHopTac(HopTac hopTac);
        Task UpdateHopTac(HopTac hopTac);
        Task DeleteHopTac(int id);
    }
}
