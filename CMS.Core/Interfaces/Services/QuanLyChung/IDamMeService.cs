using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IDamMeService
    {
        Task<IQueryable<DamMe>> GetDamMe(string keywords = null);
        Task<DamMe> GetDamMeById(int id);
        Task CreateDamMe(DamMe damMe);
        Task UpdateDamMe(DamMe damMe);
        Task DeleteDamMe(int id);
    }
}
