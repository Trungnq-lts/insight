using CMS.Core.Entities.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services.TaskManagement
{
    public interface ITagCongViecService
    {
        public IQueryable<TagCongViec> GetTagCongViec(int? congViecId = null, int? tagId = null);
        public Task<ServiceResult> CreateTagCongViec(TagCongViec tagCongViec);
        public Task DeleteTagCongViec(int id);
    }
}
