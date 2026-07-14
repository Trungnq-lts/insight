using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IGiaiDauService
    {
        IQueryable<GiaiDau> GetGiaiDau(string keywords = null, int? theThucThiDauId = null, int? soVong = null, int? gioiHanDoiThu = null, int? gioiHanElo = null, int? ngonNguDauId = null);
        Task<GiaiDau> GetGiaiDauById(int id);
        Task CreateGiaiDau(GiaiDau GiaiDau);
        Task UpdateGiaiDau(GiaiDau GiaiDau);
        Task DeleteGiaiDau(int id);
        Task<GiaiDau> KetQuaGiaiDau(int id);
    }
}
