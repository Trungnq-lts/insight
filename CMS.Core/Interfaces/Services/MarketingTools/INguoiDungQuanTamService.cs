using CMS.Core.Entities;
using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface INguoiDungQuanTamService
    {
        public IQueryable<NguoiDungQuanTam> GetNguoiDungQuanTam(string keywords, int? creatorId = null, int? trangThaiHienTai = null, DateTime? ngayCapNhatTrangThai = null);
        public Task<NguoiDungQuanTam> GetNguoiDungQuanTamById(int id);
        public Task<ServiceResult> CreateNguoiDungQuanTam(NguoiDungQuanTam nguoiDungQuanTam, int creatorId);
        public Task UpdateNguoiDungQuanTam(NguoiDungQuanTam nguoiDungQuanTam, int updaterId);
        public Task DeleteNguoiDungQuanTam(int id);
        public Task<ServiceResult> CreateCongViecMarketing(int nguoiDungQuanTamId, CongViec congViec, int creatorId);
    }
}