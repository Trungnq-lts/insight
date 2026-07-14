using CMS.Core.Entities.TaskManagement;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Core.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.TaskManagement
{
    public class TagService : ITagService
    {
        private readonly IRepository<Tag> _tagRepository;
        private readonly IRepository<TagCongViec> _tagCongViecRepository;
        public TagService(IRepository<Tag> tagRepository, IRepository<TagCongViec> tagCongViecRepository)
        {
            _tagRepository = tagRepository;
            _tagCongViecRepository = tagCongViecRepository;
        }
        public async Task<ServiceResult> CreateTag(Tag tag)
        {
            if (_tagRepository.TableUntracked.Any(x => x.TenTag == tag.TenTag))
                return ServiceResult.Failed("ten tag da ton tai");
            await _tagRepository.AddAsync(tag);
            return ServiceResult.Success;
        }

        public async Task DeleteTag(int id)
        {
            var tag = _tagRepository.GetById(id);
            var dSTagCongViec = _tagCongViecRepository.TableUntracked.Where(x => x.TagId == id);
            await _tagCongViecRepository.DeleteRangeAsync(dSTagCongViec);
            await _tagRepository.DeleteAsync(tag);
        }

        public IQueryable<Tag> GetTag(string keywords)
        {
            var query = _tagRepository.TableUntracked.AsQueryable();
            if (keywords.HasValue())
            {
                query = query.Where(x => x.TenTag.Contains(keywords));
            }
            return query;
        }

        public async Task<Tag> GetTagByTenTag(string tenTag)
        {
            return await _tagRepository.TableUntracked.FirstOrDefaultAsync(x => x.TenTag == tenTag);
        }
    }
}
