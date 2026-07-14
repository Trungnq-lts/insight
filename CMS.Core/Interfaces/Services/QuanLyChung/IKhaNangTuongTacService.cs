using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IKhaNangTuongTacService
    {
        Task<IQueryable<KhaNangTuongTac>> GetTuongTac(string keywords = null);
        Task<KhaNangTuongTac> GetTuongTacById(int id);
        Task CreateTuongTac(KhaNangTuongTac tuongTac);
        Task UpdateTuongTac(KhaNangTuongTac tuongTac);
        Task DeleteTuongTac(int id);
    }
}
