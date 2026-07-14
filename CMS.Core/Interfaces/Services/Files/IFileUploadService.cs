using CMS.Core.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Interfaces.Services
{
    public interface IFileUploadService
    {
        public Task CreateFileUpload(FileUpload fileUpload);
        public IQueryable<FileUpload> GetFileUploads(string key = null);
    }
}
