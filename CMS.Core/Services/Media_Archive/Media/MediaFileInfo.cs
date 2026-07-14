using CMS.Core.Entities.Media;
using CMS.Core.Extensions;
using CMS.Core.Services.IO;
using CMS.Core.Services.Media.Storage;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;

namespace CMS.Core.Services.Media
{
    public partial class MediaFileInfo : IFile
    {
        private string _url;
        
        private readonly IMediaStorageProvider _storageProvider;
        private readonly IMediaUrlGenerator _urlGenerator;

        public MediaFileInfo(MediaFile file, IMediaStorageProvider storageProvider, IMediaUrlGenerator urlGenerator, string directory)
        {
            File = file;
            Directory = directory.EmptyNull();

            if (File.Width.HasValue && File.Height.HasValue)
            {
                Dimensions = new Size(File.Width.Value, File.Height.Value);
            }

            _storageProvider = storageProvider;
            _urlGenerator = urlGenerator;
        }

        public MediaFile File { get; }
        public int Id => File.Id;

        public int? FolderId => File.FolderId;

        public string MimeType => File.MimeType;

        public string MediaType => File.MediaType;

        public bool IsTransient => File.IsTransient;

        public bool Deleted => File.Deleted;

        public bool Hidden => File.Hidden;

        public DateTime CreatedOn => File.CreatedOn;

        public static explicit operator MediaFile(MediaFileInfo fileInfo) => fileInfo.File;

        #region IFile

        public string Path => (Directory + "/" + File.Name).Trim('/');

        public string Directory { get; }

        public string Name => File.Name;

        public string Title => System.IO.Path.GetFileNameWithoutExtension(File.Name);

        public long Size => File.Size;

        public DateTime LastUpdated => File.UpdatedOn;

        public string Extension => "." + File.Extension;

        public Size Dimensions { get; }

        public string Url
        {
            get { return _url ?? (_url = _urlGenerator.GenerateUrl(this, null)); }
        }

        public bool Exists => File.Id > 0;

        public Stream OpenRead()
        {
            return _storageProvider?.OpenRead(File);
        }

        public Stream CreateFile()
        {
            throw new NotSupportedException();
        }

        public Task<Stream> CreateFileAsync()
        {
            throw new NotSupportedException();
        }

        public Stream OpenWrite()
        {
            throw new NotSupportedException();
        }

        #endregion
    }
}
