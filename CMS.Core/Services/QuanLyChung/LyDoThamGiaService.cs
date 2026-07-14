using CMS.Core.Entities;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using System.Linq;

namespace CMS.Core.Services
{
    public class LyDoThamGiaService : ILyDoThamGiaService
    {
        private readonly IRepository<LyDoThamGia> _lyDoThamGiaRepository;
        public LyDoThamGiaService(IRepository<LyDoThamGia> lyDoThamGiaRepository)
        {
            _lyDoThamGiaRepository = lyDoThamGiaRepository;

        }
        public IQueryable<LyDoThamGia> GetLyDoThamGia(string keywords)
        {
            var query = _lyDoThamGiaRepository.TableUntracked;
            return query;
        }
    }
}
