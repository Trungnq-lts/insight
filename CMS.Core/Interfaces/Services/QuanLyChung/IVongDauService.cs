using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IVongDauService
    {
        IQueryable<VongDau> GetVongDau(string keywords = null);
        Task<VongDau> GetVongDauById(int id);
        Task CreateVongDau(VongDau VongDau);
        Task UpdateVongDau(VongDau VongDau);
        Task DeleteVongDau(int id);
        Task StartVongDau(int id);
        Task EndVongDau(int id);
    }
}
