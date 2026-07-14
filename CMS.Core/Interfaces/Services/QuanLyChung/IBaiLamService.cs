using CMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.QuanLyChung
{
    public interface IBaiLamService
    {
        public IQueryable<BaiLam> GetBaiLam(int? baiThiDauId, int? doiThuId);
        public Task<BaiLam> GetBaiLamById(int id);
        public Task CreateBaiLam(BaiLam BaiLam);
        public Task UpdateBaiLam(BaiLam BaiLam);
        public Task DeleteBaiLam(int id);
    }
}