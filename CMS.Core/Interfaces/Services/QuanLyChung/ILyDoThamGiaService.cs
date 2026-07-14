using CMS.Core.Entities;
using System.Linq;

namespace CMS.Core.Interfaces.Services
{
    public interface ILyDoThamGiaService
    {
        public IQueryable<LyDoThamGia> GetLyDoThamGia(string keywords);

        //public Task CreateLyDoHocVienThamGia(BaiTap baiTap);
    }
}
