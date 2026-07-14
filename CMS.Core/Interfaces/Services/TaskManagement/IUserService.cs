using CMS.Core.Entities;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface IUserService
    {
        public Task<HocVien> GetHocVienByUsername(string username);
    }
}
