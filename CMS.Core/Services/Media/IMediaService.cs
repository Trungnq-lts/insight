using CMS.Core.Entities.Media;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.Media
{
    public partial interface IMediaService
    {
        bool FileExists(int folderId, string name);
        MediaFile GetFileById(int id);
        IList<MediaFile> GetFilesByIds(int[] ids);
        public IQueryable<MediaFile> GetMediaFiles(string keywords, int? folderId = null, string owner = null);

        MediaFile SaveFile(int folderId, string fileName, string path, Stream stream, bool isTransient = true);
        Task<MediaFile> SaveFileAsync(int folderId, string fileName, string path, Stream stream, string owner, bool isTransient = true);
        Task<MediaFile> SaveFileBaiTapAsync(int chiTietTapLamId, string fileName, string path, Stream stream, string owner, bool isTransient = true);
        Task UpdateFileBaiTap(List<MediaFile> lstFileMoi, int chiTietTapLamId, string owner, bool isTransient);
        Task DeleteFile(int fileId, bool permanent);
        MediaFile CopyFile(MediaFile file, string destinationFileName);
        MediaFile MoveFile(MediaFile file, string destinationFileName);

        public IQueryable<MediaFolder> GetMediaFolders(string keywords, int? parentFolderId = null, string owner = null);

        public Task<MediaFolder> GetMediaFolderById(int id, string owner = null);
        bool FolderExists(string path);
        public Task<MediaFolder> CreateFolder(MediaFolder folder, string account);
        public MediaFolder MoveFolder(string path, string destinationPath);
        public MediaFolder CopyFolder(string path, string destinationPath);
        public Task DeleteFolder(int folderId, bool permanent = false);
    }
}
