using CMS.Core.Entities.TaskManagement;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class TagCongViecService : ITagCongViecService
    {
        private readonly IRepository<TagCongViec> _tagCongViecRepository;
        public TagCongViecService(IRepository<TagCongViec> tagCongViecRepository)
        {
            _tagCongViecRepository = tagCongViecRepository;
        }
        public async Task<ServiceResult> CreateTagCongViec(TagCongViec tagCongViec)
        {
            if (_tagCongViecRepository.TableUntracked.Any(x => x.TagId == tagCongViec.TagId
                && x.CongViecId == tagCongViec.CongViecId))
                return ServiceResult.Failed("tag cong viec da ton tai");
            await _tagCongViecRepository.AddAsync(tagCongViec);
            return ServiceResult.Success;
        }

        public async Task DeleteTagCongViec(int id)
        {
            var tagCongViec = _tagCongViecRepository.GetById(id);
            await _tagCongViecRepository.DeleteAsync(tagCongViec);
        }

        public IQueryable<TagCongViec> GetTagCongViec(int? congViecId = null, int? tagId = null)
        {
            var query = _tagCongViecRepository.TableUntracked.AsQueryable();
            if (congViecId.HasValue)
            {
                query = query.Where(x => x.CongViecId == congViecId);
            }
            if (tagId.HasValue)
            {
                query = query.Where(x => x.TagId == tagId);
            }
            return query;
        }

    }
}
