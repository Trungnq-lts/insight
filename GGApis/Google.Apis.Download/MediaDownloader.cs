using Google.Apis.Http;
using Google.Apis.Logging;
using Google.Apis.Media;
using Google.Apis.Services;
using Google.Apis.Util;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Download
{
    /// <summary>
    /// A media downloader implementation which handles media downloads.
    /// </summary>
    public class MediaDownloader : IMediaDownloader
    {
        /// <summary>
        /// Download progress model, which contains the status of the download, the amount of bytes whose where 
        /// downloaded so far, and an exception in case an error had occurred.
        /// </summary>
        private class DownloadProgress : IDownloadProgress
        {
            /// <summary>Gets or sets the status of the download.</summary>
            public DownloadStatus Status
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the amount of bytes that have been downloaded so far.</summary>
            public long BytesDownloaded
            {
                get;
                private set;
            }

            /// <summary>Gets or sets the exception which occurred during the download or <c>null</c>.</summary>
            public Exception Exception
            {
                get;
                private set;
            }

            /// <summary>Constructs a new progress instance.</summary>
            /// <param name="status">The status of the download.</param>
            /// <param name="bytes">The number of bytes received so far.</param>
            public DownloadProgress(DownloadStatus status, long bytes)
            {
                Status = status;
                BytesDownloaded = bytes;
            }

            /// <summary>Constructs a new progress instance.</summary>
            /// <param name="exception">An exception which occurred during the download.</param>
            /// <param name="bytes">The number of bytes received before the exception occurred.</param>
            public DownloadProgress(Exception exception, long bytes)
            {
                Status = DownloadStatus.Failed;
                BytesDownloaded = bytes;
                Exception = exception;
            }
        }

        /// <summary>
        /// CountedBuffer bundles together a byte buffer and a count of valid bytes.
        /// </summary>
        private class CountedBuffer
        {
            public byte[] Data
            {
                get;
                set;
            }

            /// <summary>
            /// How many bytes at the beginning of Data are valid.
            /// </summary>
            public int Count
            {
                get;
                private set;
            }

            /// <summary>
            /// Returns true if the buffer contains no data.
            /// </summary>
            public bool IsEmpty => Count == 0;

            public CountedBuffer(int size)
            {
                Data = new byte[size];
                Count = 0;
            }

            /// <summary>
            /// Read data from stream until the stream is empty or the buffer is full.
            /// </summary>
            /// <param name="stream">Stream from which to read.</param>
            /// <param name="cancellationToken">Cancellation token for the operation.</param>
            public async Task Fill(Stream stream, CancellationToken cancellationToken)
            {
                while (Count < Data.Length)
                {
                    int read = await stream.ReadAsync(Data, Count, Data.Length - Count, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                    if (read != 0)
                    {
                        Count += read;
                        continue;
                    }
                    break;
                }
            }

            /// <summary>
            /// Remove the first n bytes of the buffer. Move any remaining valid bytes to the beginning.
            /// Trying to remove more bytes than the buffer contains just clears the buffer.
            /// </summary>
            /// <param name="n">The number of bytes to remove.</param>
            public void RemoveFromFront(int n)
            {
                if (n >= Count)
                {
                    Count = 0;
                    return;
                }
                Array.Copy(Data, n, Data, 0, Count - n);
                Count -= n;
            }
        }

        private static readonly ILogger Logger;

        /// <summary>The service which this downloader belongs to.</summary>
        private readonly IClientService service;

        private const int MB = 1048576;

        /// <summary>Maximum chunk size. Default value is 10*MB.</summary>
        public const int MaximumChunkSize = 10485760;

        private int chunkSize = 10485760;

        /// <summary>
        /// Gets or sets the amount of data that will be downloaded before notifying the caller of
        /// the download's progress.
        /// Must not exceed <see cref="F:Google.Apis.Download.MediaDownloader.MaximumChunkSize" />.
        /// Default value is <see cref="F:Google.Apis.Download.MediaDownloader.MaximumChunkSize" />.
        /// </summary>
        public int ChunkSize
        {
            get
            {
                return chunkSize;
            }
            set
            {
                if (value > 10485760)
                {
                    throw new ArgumentOutOfRangeException("ChunkSize");
                }
                chunkSize = value;
            }
        }

        /// <summary>
        /// The range header for the request, if any. This can be used to download specific parts
        /// of the requested media.
        /// </summary>
        public RangeHeaderValue Range
        {
            get;
            set;
        }

        /// <summary>
        /// A provider for response stream interceptors. Each time a response is produced, the provider
        /// is called, and can return <c>null</c> if interception is not required, or an interceptor for
        /// that response. The provider itself should not read the response's content stream, but can check headers.
        /// </summary>
        public Func<HttpResponseMessage, StreamInterceptor> ResponseStreamInterceptorProvider
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the callback for modifying requests made when downloading.
        /// </summary>
        public Action<HttpRequestMessage> ModifyRequest
        {
            get;
            set;
        }

        /// <inheritdoc />
        public event Action<IDownloadProgress> ProgressChanged;

        static MediaDownloader()
        {
            Logger = ApplicationContext.Logger.ForType<MediaDownloader>();
            UriPatcher.PatchUriQuirks();
        }

        /// <summary>
        /// Updates the current progress and call the <see cref="E:Google.Apis.Download.MediaDownloader.ProgressChanged" /> event to notify listeners.
        /// </summary>
        private void UpdateProgress(IDownloadProgress progress)
        {
            this.ProgressChanged?.Invoke(progress);
        }

        /// <summary>Constructs a new downloader with the given client service.</summary>
        public MediaDownloader(IClientService service)
        {
            this.service = service;
        }

        /// <inheritdoc />
        public IDownloadProgress Download(string url, Stream stream)
        {
            return DownloadCoreAsync(url, stream, CancellationToken.None).Result;
        }

        /// <inheritdoc />
        public async Task<IDownloadProgress> DownloadAsync(string url, Stream stream)
        {
            return await DownloadAsync(url, stream, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <inheritdoc />
        public async Task<IDownloadProgress> DownloadAsync(string url, Stream stream, CancellationToken cancellationToken)
        {
            return await DownloadCoreAsync(url, stream, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <summary>
        /// The core download logic. We download the media and write it to an output stream
        /// ChunkSize bytes at a time, raising the ProgressChanged event after each chunk.
        ///
        /// The chunking behavior is largely a historical artifact: a previous implementation
        /// issued multiple web requests, each for ChunkSize bytes. Now we do everything in
        /// one request, but the API and client-visible behavior are retained for compatibility.
        /// </summary>
        /// <param name="url">The URL of the resource to download.</param>
        /// <param name="stream">The download will download the resource into this stream.</param>
        /// <param name="cancellationToken">A cancellation token to cancel this download in the middle.</param>
        /// <returns>A task with the download progress object. If an exception occurred during the download, its 
        /// <see cref="P:Google.Apis.Download.IDownloadProgress.Exception" /> property will contain the exception.</returns>
        private async Task<IDownloadProgress> DownloadCoreAsync(string url, Stream stream, CancellationToken cancellationToken)
        {
            url.ThrowIfNull("url");
            stream.ThrowIfNull("stream");
            if (!stream.CanWrite)
            {
                throw new ArgumentException("stream doesn't support write operations");
            }
            UriBuilder uri = new UriBuilder(url);
            if (uri.Query == null || uri.Query.Length <= 1)
            {
                uri.Query = "alt=media";
            }
            else
            {
                uri.Query = uri.Query.Substring(1) + "&alt=media";
            }
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri.Uri);
            request.Headers.Range = Range;
            if (ResponseStreamInterceptorProvider != null)
            {
                request.Properties["__ResponseStreamInterceptorProviderKey"] = ResponseStreamInterceptorProvider;
            }
            ModifyRequest?.Invoke(request);
            long bytesReturned = 0L;
            try
            {
                HttpCompletionOption completionOption = HttpCompletionOption.ResponseHeadersRead;
                using (HttpResponseMessage response = await service.HttpClient.SendAsync(request, completionOption, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw await MediaApiErrorHandling.ExceptionForResponseAsync(service, response).ConfigureAwait(continueOnCapturedContext: false);
                    }
                    OnResponseReceived(response);
                    using (Stream responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false))
                    {
                        CountedBuffer buffer = new CountedBuffer(ChunkSize + 1);
                        while (true)
                        {
                            await buffer.Fill(responseStream, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                            int bytesToReturn = Math.Min(ChunkSize, buffer.Count);
                            OnDataReceived(buffer.Data, bytesToReturn);
                            await stream.WriteAsync(buffer.Data, 0, bytesToReturn, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                            bytesReturned += bytesToReturn;
                            buffer.RemoveFromFront(ChunkSize);
                            if (buffer.IsEmpty)
                            {
                                break;
                            }
                            UpdateProgress(new DownloadProgress(DownloadStatus.Downloading, bytesReturned));
                        }
                    }
                    OnDownloadCompleted();
                    DownloadProgress finalProgress = new DownloadProgress(DownloadStatus.Completed, bytesReturned);
                    UpdateProgress(finalProgress);
                    return finalProgress;
                }
            }
            catch (TaskCanceledException ex2)
            {
                Logger.Error(ex2, "Download media was canceled");
                UpdateProgress(new DownloadProgress(ex2, bytesReturned));
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Exception occurred while downloading media");
                DownloadProgress progress = new DownloadProgress(ex, bytesReturned);
                UpdateProgress(progress);
                return progress;
            }
        }

        /// <summary>
        /// Called when a successful HTTP response is received, allowing subclasses to examine headers.
        /// </summary>
        /// <remarks>
        /// For unsuccessful responses, an appropriate exception is thrown immediately, without this method
        /// being called.
        /// </remarks>
        /// <param name="response">HTTP response received.</param>
        protected virtual void OnResponseReceived(HttpResponseMessage response)
        {
        }

        /// <summary>
        /// Called when an HTTP response is received, allowing subclasses to examine data before it's
        /// written to the client stream.
        /// </summary>
        /// <param name="data">Byte array containing the data downloaded.</param>
        /// <param name="length">Length of data downloaded in this chunk, in bytes.</param>
        protected virtual void OnDataReceived(byte[] data, int length)
        {
        }

        /// <summary>
        /// Called when a download has completed, allowing subclasses to perform any final validation
        /// or transformation.
        /// </summary>
        protected virtual void OnDownloadCompleted()
        {
        }
    }
}
