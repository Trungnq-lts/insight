using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Core.Interfaces.Services
{
    public interface IVideoBaiGiangService
    {
        public IQueryable<VideoBaiGiang> GetVideoBaiGiang(string keywords = null, HostVideo? defaultHostId = null);
        public Task<VideoBaiGiang> GetVideoBaiGiangById(int id);
        public Task CreateVideoBaiGiang(VideoBaiGiang videoBaiGiang);
        public Task<ServiceResult> UpdateVideoBaiGiang(VideoBaiGiang videoBaiGiang);
        public Task DeleteVideoBaiGiang(int id);
    }
}