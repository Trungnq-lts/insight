using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Download
{
    /// <summary>Media download which uses download file part by part, by <see cref="P:Google.Apis.Download.IMediaDownloader.ChunkSize" />.</summary>
    public interface IMediaDownloader
    {
        /// <summary>Gets or sets the chunk size to download, it defines the size of each part.</summary>
        int ChunkSize
        {
            get;
            set;
        }

        /// <summary>An event which notifies when the download status has been changed.</summary>
        event Action<IDownloadProgress> ProgressChanged;

        /// <summary>Downloads synchronously the given URL to the given stream.</summary>
        IDownloadProgress Download(string url, Stream stream);

        /// <summary>Downloads asynchronously the given URL to the given stream.</summary>
        Task<IDownloadProgress> DownloadAsync(string url, Stream stream);

        /// <summary>
        /// Downloads asynchronously the given URL to the given stream. This download method supports a cancellation 
        /// token to cancel a request before it was completed.
        /// </summary>
        /// <remarks>
        /// In case the download fails <see cref="P:Google.Apis.Download.IDownloadProgress.Exception" /> will contain the exception that
        /// cause the failure. The only exception which will be thrown is 
        /// <see cref="T:System.Threading.Tasks.TaskCanceledException" /> which indicates that the task was canceled.
        /// </remarks>
        Task<IDownloadProgress> DownloadAsync(string url, Stream stream, CancellationToken cancellationToken);
    }
}
