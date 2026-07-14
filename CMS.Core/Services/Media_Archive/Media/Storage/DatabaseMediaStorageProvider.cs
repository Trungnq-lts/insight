using CMS.Core.Entities.Media;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Core.Services.Media.Storage
{
	public class DatabaseMediaStorageProvider : IMediaStorageProvider, ISupportsMediaMoving
	{
		private readonly IRepository<MediaStorage> _mediaStorageRepo;
		private readonly IRepository<MediaFile> _mediaFileRepo;

		public DatabaseMediaStorageProvider(
			IRepository<MediaStorage> mediaStorageRepo,
			IRepository<MediaFile> mediaFileRepo)
		{
			_mediaStorageRepo = mediaStorageRepo;
			_mediaFileRepo = mediaFileRepo;
		}

		public static string SystemName
		{
			get { return "MediaStorage.SmartStoreDatabase"; }
		}

		public bool IsCloudStorage { get; } = false;

		public string GetPublicUrl(MediaFile mediaFile)
		{
			return null;
		}

		public long GetSize(MediaFile mediaFile)
		{
			return mediaFile.MediaStorage?.Data?.LongLength ?? 0;
		}

		public Stream OpenRead(MediaFile mediaFile)
		{
			return mediaFile.MediaStorage?.Data?.ToStream();
		}

		public byte[] Load(MediaFile mediaFile)
		{
			return mediaFile.MediaStorage?.Data ?? new byte[0];
		}

		public Task<byte[]> LoadAsync(MediaFile mediaFile)
		{
			return Task.FromResult(Load(mediaFile));
		}

		public void Save(MediaFile mediaFile, Stream stream)
		{
			using (stream ?? new MemoryStream())
			{
				mediaFile.ApplyBlob(stream.ToByteArray());
			}

			_mediaFileRepo.Update(mediaFile);
		}

		public async Task SaveAsync(MediaFile mediaFile, Stream stream)
		{
			using (stream ?? new MemoryStream())
			{
				mediaFile.ApplyBlob(await stream.ToByteArrayAsync());
			}

			_mediaFileRepo.Update(mediaFile);
		}

		public void Remove(params MediaFile[] mediaFiles)
		{
			using (var scope = new DbContextScope(ctx: _mediaFileRepo.Context, autoCommit: false))
			{
				foreach (var media in mediaFiles)
				{
					media.ApplyBlob(null);
				}

				scope.Commit();
			}
		}

		public void ChangeExtension(MediaFile mediaFile, string extension)
		{
			// Do nothing
		}

		public void MoveTo(ISupportsMediaMoving target, MediaMoverContext context, MediaFile mediaFile)
		{
			if (mediaFile.MediaStorage != null)
			{
				// Let target store data (into a file for example)
				target.Receive(context, mediaFile, mediaFile.MediaStorage.Data);

				// Remove picture binary from DB
				try
				{
					mediaFile.MediaStorageId = null;
					mediaFile.MediaStorage = null;
					_mediaFileRepo.Update(mediaFile);
				}
				catch { }

				context.ShrinkDatabase = true;
			}
		}

		public void Receive(MediaMoverContext context, MediaFile mediaFile, byte[] data)
		{
			// store data for later bulk commit
			if (data != null && data.LongLength > 0)
			{
				// Requires autoDetectChanges set to true or remove explicit entity detaching
				mediaFile.MediaStorage = new MediaStorage { Data = data };
			}
		}

		public Task ReceiveAsync(MediaMoverContext context, MediaFile mediaFile, byte[] data)
		{
			Receive(context, mediaFile, data);
			return Task.FromResult(0);
		}

		public void OnCompleted(MediaMoverContext context, bool succeeded)
		{
			// nothing to do
		}
	}
}
