using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IBaiThiDauService
    {
        public IQueryable<BaiThiDau> GetBaiThiDau(int? vongDauId, int? baiDauId);
        public Task<BaiThiDau> GetBaiThiDauById(int id);
        public Task CreateBaiThiDau(BaiThiDau baiThiDau);
        public Task UpdateBaiThiDau(BaiThiDau baiThiDau);
        public Task DeleteBaiThiDau(int id);
    }
}
