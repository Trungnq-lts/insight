using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CMS.Core.Entities.Media;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using CMS.Core.Services.Media.Storage;

namespace CMS.Core.Services.Media
{
    public partial class DownloadService : IDownloadService
    {
        private readonly IRepository<Download> _downloadRepository;
        private readonly IMediaService _mediaService;
        private readonly Provider<IMediaStorageProvider> _storageProvider;

		public DownloadService(
			IRepository<Download> downloadRepository,
            IMediaService mediaService,
            ISettingService settingService,
			IProviderManager providerManager)
        {
            _downloadRepository = downloadRepository;
            _mediaService = mediaService;

			var systemName = settingService.GetSettingByKey("Media.Storage.Provider", DatabaseMediaStorageProvider.SystemName);

			_storageProvider = providerManager.GetProvider<IMediaStorageProvider>(systemName);
		}

		public virtual Download GetDownloadById(int downloadId)
        {
            if (downloadId == 0)
                return null;
            
            var download = _downloadRepository.Table.Include(x => x.MediaFile).FirstOrDefault(x => x.Id == downloadId);
            return download;
        }
		public virtual IList<Download> GetDownloadsFor<TEntity>(TEntity entity) where TEntity : SharedKernel.BaseEntity
        {
			return GetDownloadsFor(entity.Id, entity.GetUnproxiedType().Name);
		}

		public virtual IList<Download> GetDownloadsFor(int entityId, string entityName)
		{
			if (entityId > 0)
			{
				var downloads = (from x in _downloadRepository.Table.Include(x => x.MediaFile)
                                 where x.EntityId == entityId && x.EntityName == entityName
								 select x).ToList();

				if (downloads.Any())
				{
					var idsOrderedByVersion = downloads
						.Select(x => new { x.Id, Version = new SemanticVersion(x.FileVersion.HasValue() ? x.FileVersion : "1.0.0.0") })
						.OrderBy(x => x.Version)
						.Select(x => x.Id);

					downloads = new List<Download>(downloads.OrderBySequence(idsOrderedByVersion));

					return downloads;
				}
			}

			return new List<Download>();
		}

        public virtual Download GetDownloadByVersion(int entityId, string entityName, string fileVersion)
        {
            if (entityId > 0 && fileVersion.HasValue() && entityName.HasValue())
            {
                var download = (from x in _downloadRepository.Table.Include(x => x.MediaFile)
                                where x.EntityId == entityId && x.EntityName.Equals(entityName) && x.FileVersion.Equals(fileVersion)
                                select x).FirstOrDefault();
                
                return download;
            }

            return null;
        }


        public virtual Download GetDownloadByGuid(Guid downloadGuid)
        {
            if (downloadGuid == Guid.Empty)
            {
                return null;
            }

            var query = from x in _downloadRepository.Table.Include(x => x.MediaFile)
                        where x.DownloadGuid == downloadGuid
                        select x;

            var download = query.FirstOrDefault();
            return download;
        }

        public virtual void DeleteDownload(Download download)
        {

			_downloadRepository.Delete(download);
        }

        public virtual void InsertDownload(Download download)
        {
            _downloadRepository.Add(download);
        }

        public virtual void InsertDownload(Download download, Stream stream, string fileName)
        {
            var path = _mediaService.CombinePaths(SystemAlbumProvider.Downloads, fileName.ToValidFileName());
            var file = _mediaService.SaveFile(path, stream, dupeFileHandling: DuplicateFileHandling.Rename);
            file.File.Hidden = true;
            download.MediaFile = file.File;

            _downloadRepository.Add(download);

            // Why saving a second time?? Don't do it!
            // Save to storage.
            //_storageProvider.Value.Save(file.File, stream);
        }

		public virtual void UpdateDownload(Download download)
        {
            download.UpdatedOn = DateTime.UtcNow;

            _downloadRepository.Update(download);
        }

		public virtual byte[] LoadDownloadBinary(Download download)
		{

			return _storageProvider.Value.Load(download.MediaFile);
		}
    }
}
