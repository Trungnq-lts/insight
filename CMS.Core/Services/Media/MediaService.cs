using CMS.Core.Entities;
using CMS.Core.Entities.Media;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.IO;
using CMS.Core.Services.IO;
using CMS.Core.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Core.Services.Media
{
    public partial class MediaService : IMediaService
    {
        private readonly IRepository<MediaFile> _mediaFileRepository;
        private readonly IRepository<MediaFolder> _mediaFolderRepository;
        private readonly IRepository<MediaFileBaiLam> _mediaFileBaiLamRepository;
        private readonly IMediaTypeResolver _typeResolver;
        private readonly IImageProcessor _imageProcessor;


        public MediaService(
            IRepository<MediaFile> mediaFileRepository,
            IRepository<MediaFolder> mediaFolderRepository,
            IRepository<MediaFileBaiLam> mediaFileBaiLamRepository,
            IMediaTypeResolver typeResolver,
            IImageProcessor imageProcessor)
        {
            _mediaFileRepository = mediaFileRepository;
            _mediaFolderRepository = mediaFolderRepository;
            _mediaFileBaiLamRepository = mediaFileBaiLamRepository;
            _typeResolver = typeResolver;
            _imageProcessor = imageProcessor;
        }

        #region Read

        public bool FileExists(int folderId, string name)
        {
            Guard.NotEmpty(name, nameof(name));
            Guard.NotNull(folderId, nameof(folderId));

            var mediaFileExists = _mediaFileRepository.TableUntracked.Any(x => x.Name == name && x.FolderId == folderId);

            return mediaFileExists;
        }

        public MediaFile GetFileById(int id)
        {
            if (id <= 0)
                return null;

            var mediaFile = _mediaFileRepository.TableUntracked.FirstOrDefault(x => x.Id == id);

            return mediaFile;
        }

        public IList<MediaFile> GetFilesByIds(int[] ids)
        {
            Guard.NotNull(ids, nameof(ids));

            var query = _mediaFileRepository.TableUntracked.Where(x => ids.Contains(x.Id));

            return query.ToList();
        }
        public IQueryable<MediaFile> GetMediaFiles(string keywords, int? folderId = null, string owner = null)
        {
            var query = _mediaFileRepository.TableUntracked;

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(x =>
                        x.Name.Contains(keywords)
                    );
            }
            if (folderId.HasValue)
            {
                query = query
                    .Where(x =>
                        x.FolderId == folderId
                    );
            }
            if (!string.IsNullOrEmpty(owner))
            {
                query = query
                    .Where(x =>
                        x.Owner == owner
                        || x.Owner == null
                    );
            }
            return query;
        }

        #endregion

        #region Create/Update/Delete
        protected Stream ProcessFile(
           ref MediaFile file,
           int folderId,
           string fileName,
           Stream inStream,
           bool isTransient = true)
        {
            file = file ?? new MediaFile
            {
                IsTransient = isTransient,
                FolderId = folderId
            };

            file.Name = fileName;
            file.Extension = Path.GetExtension(fileName).EmptyNull().TrimStart('.');
            file.MimeType = MimeTypes.MapNameToMimeType(fileName);
            if (file.MediaType == null)
            {
                file.MediaType = _typeResolver.Resolve(file.Extension, file.MimeType);
            }

            // Process image
            if (inStream != null && inStream.Length > 0 && file.MediaType == MediaType.Image && ProcessImage(file, inStream, out var outStream, out var size))
            {
                inStream = outStream;
                file.Size = (int)outStream.Length;
                file.Width = size.Width;
                file.Height = size.Height;
                file.PixelSize = size.Width * size.Height;
            }
            else
            {
                file.RefreshMetadata(inStream);
            }

            return inStream;
        }
        public MediaFile SaveFile(int folderId, string fileName, string path, Stream stream, bool isTransient = true)
        {
            var file = _mediaFileRepository.TableUntracked
                .FirstOrDefault(x => x.Name == fileName && x.FolderId == folderId);
            var folder = _mediaFolderRepository.TableUntracked
                .FirstOrDefault(x => x.Id == folderId);
            stream = ProcessFile(ref file, folderId, fileName, stream, isTransient);

            if (file.Id == 0)
            {
                file.FileKey = Guid.NewGuid();
                _mediaFileRepository.Add(file);
            }
            else
            {
                _mediaFileRepository.Update(file);
            }
            if (stream != null)
            {
                // create folder if it does not exist yet
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                string filePath = Path.Combine(path, file.FileKey.ToString());

                using (stream)
                {
                    using (var outputStream = File.Create(path))
                    {
                        outputStream.SetLength(0);
                        stream.CopyTo(outputStream);
                    }
                }
            }

            return file;
        }

        public async Task<MediaFile> SaveFileAsync(int folderId, string fileName, string path, Stream stream, string owner, bool isTransient = true)
        {
            var files = _mediaFileRepository.TableUntracked.Where(x => x.Name == fileName && x.FolderId == folderId && x.Owner == owner).AsEnumerable();
            MediaFile file = null;
            stream = ProcessFile(ref file, folderId, fileName, stream, isTransient);

            file.Version = files.Count() <= 0 ? 1 : files.Max(x => x.Version) + 1;
            file.FileKey = Guid.NewGuid();
            file.CreatedOn = DateTime.Now;
            file.UpdatedOn = DateTime.Now;
            file.Deleted = false;
            file.Title = file.Name;
            file.Alt = file.Name;
            file.Owner = owner;
            await _mediaFileRepository.AddAsync(file);
            if (stream != null)
            {
                // create folder if it does not exist yet
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                file.Path = Path.Combine(path, file.FileKey.ToString());
                using (stream)
                {
                    using (var outputStream = File.Create(file.Path))
                    {
                        outputStream.SetLength(0);
                        stream.CopyTo(outputStream);
                    }
                }
                await _mediaFileRepository.UpdateAsync(file);
            }
            return file;
        }

        public async Task<MediaFile> SaveFileBaiTapAsync(int chiTietTapLamId, string fileName, string path, Stream stream, string owner, bool isTransient = true)
        {
            var files = _mediaFileRepository.TableUntracked
                                            .Include(x => x.MediaFileBaiLams)
                                            .Where(x => x.Name == fileName
                                                     && x.FolderId == 20
                                                     && x.Owner == owner
                                                     && x.MediaFileBaiLams.Any(y => y.ChiTietTepLamId == chiTietTapLamId))
                                            .AsEnumerable();
            MediaFile file = null;
            stream = ProcessFile(ref file, 20, fileName, stream, isTransient);

            file.Version = files.Count() <= 0 ? 1 : files.Max(x => x.Version) + 1;
            file.FileKey = Guid.NewGuid();
            file.CreatedOn = DateTime.Now;
            file.UpdatedOn = DateTime.Now;
            file.Deleted = false;
            file.Title = file.Name;
            file.Alt = file.Name;
            file.Owner = owner;
            await _mediaFileRepository.AddAsync(file);
            if (stream != null)
            {
                // create folder if it does not exist yet
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                file.Path = Path.Combine(path, file.FileKey.ToString());
                using (stream)
                {
                    using (var outputStream = File.Create(file.Path))
                    {
                        outputStream.SetLength(0);
                        stream.CopyTo(outputStream);
                    }
                }
                await _mediaFileRepository.UpdateAsync(file);
            }
            var mediaFileBaiLam = new MediaFileBaiLam()
            {
                ChiTietTepLamId = chiTietTapLamId,
                MediaFileId = file.Id
            };
            await _mediaFileBaiLamRepository.AddAsync(mediaFileBaiLam);
            return file;
        }
        public async Task UpdateFileBaiTap(List<MediaFile> lstFileMoi, int chiTietTapLamId, string owner, bool isTransient)
        {
            var lstFileHienTai = _mediaFileRepository.TableUntracked
                                                     .Include(x => x.MediaFileBaiLams)
                                                     .Where(x => x.MediaFileBaiLams.Any(y => y.ChiTietTepLamId == chiTietTapLamId) && x.Owner == owner)
                                                     ?.ToList();
            if (!lstFileHienTai.IsNullOrEmpty())
            {
                if (lstFileMoi.IsNullOrEmpty())
                {
                    foreach (var file in lstFileHienTai)
                    {
                        await DeleteFile(file.Id, true);
                    }
                }
                else
                {
                    foreach (var file in lstFileHienTai)
                    {
                        if (!lstFileMoi.Any(x => x.Id == file.Id))
                        {
                            await DeleteFile(file.Id, true);
                        }
                        else
                        {
                            if (!isTransient)
                            {
                                file.IsTransient = isTransient;
                                file.UpdatedOn = DateTime.Now;
                                await _mediaFileRepository.UpdateAsync(file);
                            }
                        }
                    }
                }
            }
        }
        public async Task DeleteFile(int fileId, bool permanent)
        {
            var file = await _mediaFileRepository.TableUntracked.FirstOrDefaultAsync(x => x.Id == fileId);
            if (!permanent)
            {
                file.Deleted = true;
                file.UpdatedOn = DateTime.Now;
                await _mediaFileRepository.UpdateAsync(file);
            }
            else
            {
                //todo: Delete from storage
                //_storageProvider.Remove(file);
                if (File.Exists(file.Path))
                    File.Delete(file.Path);

                // Delete entity
                await _mediaFileRepository.DeleteAsync(file);
            }
        }

        protected bool ProcessImage(MediaFile file, Stream inStream, out Stream outStream, out Size size)
        {
            outStream = null;
            size = Size.Empty;

            var originalSize = ImageHeader.GetDimensions(inStream, file.MimeType);

            if (!_imageProcessor.IsSupportedImage(file.Extension))
            {
                outStream = inStream;
                size = originalSize; // e.g.: image/svg+xml
                return true;
            }

            var maxSize = 1024;
            var defaultImageQuality = 100;

            var query = new ProcessImageQuery(inStream)
            {
                Quality = defaultImageQuality,
                Format = file.Extension,
                DisposeSource = true,
                IsValidationMode = true
            };

            query.MaxSize = maxSize;

            using (var result = _imageProcessor.ProcessImage(query, false))
            {
                size = new Size(result.Width, result.Height);
                outStream = result.OutputStream;
                return true;
            }
        }

        #endregion

        #region Copy & Move

        public MediaFile CopyFile(MediaFile file, string destinationFileName)
        {
            throw new NotImplementedException();
        }

        public MediaFile MoveFile(MediaFile file, string destinationFileName)
        {
            throw new NotImplementedException();
        }


        #endregion

        #region Utils
        public IQueryable<MediaFolder> GetMediaFolders(string keywords, int? parentFolderId = null, string owner = null)
        {
            var query = _mediaFolderRepository.TableUntracked
                    .Where(mediaFolder =>
                        mediaFolder.ParentId == parentFolderId
                        && !mediaFolder.Deleted
                    );

            if (!string.IsNullOrEmpty(keywords))
            {
                query = query
                    .Where(mediaFolder =>
                        mediaFolder.Name.Contains(keywords)
                    );
            }
            if (!string.IsNullOrEmpty(owner))
            {
                query = query
                    .Where(mediaFolder =>
                        mediaFolder.Owner == owner
                        || mediaFolder.Owner == null
                    );
            }
            return query;
        }

        public async Task<MediaFolder> GetMediaFolderById(int id, string owner = null)
        {
            var folder = await _mediaFolderRepository.TableUntracked
                .Include(x => x.Files)
                .Include(x => x.Parent)
                .Include(x => x.Children)
                .FirstOrDefaultAsync(x => x.Id == id && !x.Deleted);
            if (!owner.IsNullOrEmpty() && folder.Owner != null && folder.Owner != owner)
            {
                return null;
            }
            folder.Files = _mediaFileRepository.TableUntracked.Where(x => x.FolderId == folder.Id && !x.Deleted);
            return folder;
        }
        public bool FolderExists(string path)
        {
            throw new NotImplementedException();
        }

        public async Task<MediaFolder> CreateFolder(MediaFolder folder, string account)
        {
            if (_mediaFolderRepository.TableUntracked.Any(x => x.ParentId == folder.ParentId && x.Name == folder.Name))
            {
                return null;
            }
            folder.Owner = account;
            await _mediaFolderRepository.AddAsync(folder);
            return folder;
        }

        public MediaFolder MoveFolder(string path, string destinationPath)
        {
            throw new NotImplementedException();
        }

        public MediaFolder CopyFolder(string path, string destinationPath)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteFolder(int folderId, bool permanent = false)
        {
            var folder = await _mediaFolderRepository
                .TableUntracked
                .Include(x => x.Children)
                .Include(x => x.Files)
                .FirstOrDefaultAsync(x => x.Id == folderId);
            foreach (var folderChild in folder.Children)
            {
                await DeleteFolder(folderChild.Id, permanent);
            }
            foreach (var file in folder.Files)
            {
                await DeleteFile(file.Id, permanent);
            }
            if (permanent)
            {
                folder.Deleted = true;
                await _mediaFolderRepository.UpdateAsync(folder);
            }
            else
            {
                await _mediaFolderRepository.DeleteAsync(folder);
            }
        }

        #endregion
    }
}
