using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface ITagService
    {
        public IQueryable<Tag> GetTag(string keywords);
        public Task<ServiceResult> CreateTag(Tag tag);
        public Task DeleteTag(int id);
        public Task<Tag> GetTagByTenTag(string tenTag);
    }
}
