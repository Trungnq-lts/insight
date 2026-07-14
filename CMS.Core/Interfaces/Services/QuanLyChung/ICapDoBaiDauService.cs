using CMS.Core.Entities;
using CMS.Core.Entities.ThiDau;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface ICapDoBaiDauService
    {
        public IQueryable<CapDoBaiDau> GetCapDoBaiDau(string keywords);
        public Task<CapDoBaiDau> GetCapDoBaiDauById(int id);
        public Task CreateCapDoBaiDau(CapDoBaiDau capDoBaiDau);
        public Task UpdateCapDoBaiDau(CapDoBaiDau capDoBaiDau);
        public Task DeleteCapDoBaiDau(int id);
    }
}
