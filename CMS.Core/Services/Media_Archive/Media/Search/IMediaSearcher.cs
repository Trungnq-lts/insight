using CMS.Core.Entities.Media;
using System.Linq;

namespace CMS.Core.Services.Media
{
    public interface IMediaSearcher
    {
        IQueryable<MediaFile> SearchFiles(MediaSearchQuery query, MediaLoadFlags flags = MediaLoadFlags.AsNoTracking);
        IQueryable<MediaFile> PrepareQuery(MediaSearchQuery query, MediaLoadFlags flags);
        IQueryable<MediaFile> PrepareFilterQuery(MediaFilesFilter filter);
        IQueryable<MediaFile> ApplyLoadFlags(IQueryable<MediaFile> query, MediaLoadFlags flags);
    }
}