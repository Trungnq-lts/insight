using Google.Apis.Http;
using Google.Apis.Logging;
using Google.Apis.Media;
using Google.Apis.Requests;
using Google.Apis.Services;
using Google.Apis.Testing;
using Google.Apis.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Upload
{
    /// <summary>
    /// Media upload which uses Google's resumable media upload protocol to upload data.
    /// </summary>
    /// <remarks>
    /// See: https://developers.google.com/drive/manage-uploads#resumable for more information on the protocol.
    /// </remarks>
    public abstract class ResumableUpload
    {
        private sealed class InitiatedResumableUpload : ResumableUpload
        {
            private Uri _initiatedUploadUri;

            public InitiatedResumableUpload(Uri uploadUri, Stream contentStream, ResumableUploadOptions options)
                : base(contentStream, options)
            {
                _initiatedUploadUri = uploadUri;
            }

            public override Task<Uri> InitiateSessionAsync(CancellationToken cancellationToken = default(CancellationToken))
            {
                return Task.FromResult(_initiatedUploadUri);
            }
        }

        /// <summary>
        /// Callback class that is invoked on abnormal response or an exception.
        /// This class changes the request to query the current status of the upload in order to find how many bytes  
        /// were successfully uploaded before the error occurred.
        /// See https://developers.google.com/drive/manage-uploads#resume-upload for more details.
        /// </summary>
        private class ServerErrorCallback : IHttpUnsuccessfulResponseHandler, IHttpExceptionHandler
        {
            private ResumableUpload Owner
            {
                get;
                set;
            }

            /// <summary>
            /// Constructs a new callback and register it as unsuccessful response handler and exception handler on the 
            /// configurable message handler.
            /// </summary>
            public ServerErrorCallback(ResumableUpload resumable)
            {
                Owner = resumable;
            }

            public void AddToRequest(HttpRequestMessage request)
            {
                request.Properties["__ExceptionHandlerKey"] = new List<IHttpExceptionHandler>
                {
                    this
                };
                request.Properties["__UnsuccessfulResponseHandlerKey"] = new List<IHttpUnsuccessfulResponseHandler>
                {
                    this
                };
            }

            public Task<bool> HandleResponseAsync(HandleUnsuccessfulResponseArgs args)
            {
                bool result = false;
                int statusCode = (int)args.Response.StatusCode;
                if (args.SupportsRetry && args.Request.RequestUri.Equals(Owner.UploadUri) && statusCode / 100 == 5)
                {
                    result = OnServerError(args.Request);
                }
                TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
                taskCompletionSource.SetResult(result);
                return taskCompletionSource.Task;
            }

            public Task<bool> HandleExceptionAsync(HandleExceptionArgs args)
            {
                bool result = args.SupportsRetry && !args.CancellationToken.IsCancellationRequested && args.Request.RequestUri.Equals(Owner.UploadUri) && OnServerError(args.Request);
                TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
                taskCompletionSource.SetResult(result);
                return taskCompletionSource.Task;
            }

            /// <summary>Changes the request in order to resume the interrupted upload.</summary>
            private bool OnServerError(HttpRequestMessage request)
            {
                string range = string.Format("bytes */{0}", (Owner.StreamLength < 0) ? "*" : Owner.StreamLength.ToString());
                request.Headers.Clear();
                request.Method = HttpMethod.Put;
                request.SetEmptyContent().Headers.Add("Content-Range", range);
                return true;
            }
        }

        /// <summary>Class that communicates the progress of resumable uploads to a container.</summary>
        private class ResumableUploadProgress : IUploadProgress
        {
            public UploadStatus Status
            {
                get;
                private set;
            }

            public long BytesSent
            {
                get;
                private set;
            }

            public Exception Exception
            {
                get;
                private set;
            }

            /// <summary>
            /// Create a ResumableUploadProgress instance.
            /// </summary>
            /// <param name="status">The status of the upload.</param>
            /// <param name="bytesSent">The number of bytes sent so far.</param>
            public ResumableUploadProgress(UploadStatus status, long bytesSent)
            {
                Status = status;
                BytesSent = bytesSent;
            }

            /// <summary>
            /// Create a ResumableUploadProgress instance.
            /// </summary>
            /// <param name="exception">An exception that occurred during the upload.</param>
            /// <param name="bytesSent">The number of bytes sent before this exception occurred.</param>
            public ResumableUploadProgress(Exception exception, long bytesSent)
            {
                Status = UploadStatus.Failed;
                BytesSent = bytesSent;
                Exception = exception;
            }
        }

        /// <summary>
        /// Data to be passed to the application program to allow resuming an upload after a program restart.
        /// </summary>
        private class ResumeableUploadSessionData : IUploadSessionData
        {
            public Uri UploadUri
            {
                get;
                private set;
            }

            /// <summary>
            /// Create a ResumeableUploadSessionData instance to pass the UploadUri to the client.
            /// </summary>
            /// <param name="uploadUri">The resumable session URI.</param>
            public ResumeableUploadSessionData(Uri uploadUri)
            {
                UploadUri = uploadUri;
            }
        }

        /// <summary>
        /// A buffer to be uploaded. This abstraction allows us to use small byte arrays,
        /// avoiding anything which might end up on the large object heap.
        /// </summary>
        private class UploadBuffer
        {
            /// <summary>
            /// A read-only stream reading from an UploadBuffer, reading all the blocks in turn.
            /// </summary>
            private class BufferViewStream : Stream
            {
                private readonly UploadBuffer _buffer;

                private readonly int _length;

                private int _position;

                public override bool CanRead => true;

                public override bool CanSeek => true;

                public override bool CanTimeout => false;

                public override bool CanWrite => false;

                public override long Length => _length;

                public override long Position
                {
                    get
                    {
                        return _position;
                    }
                    set
                    {
                        if (value < 0 || value > int.MaxValue)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        _position = (int)value;
                    }
                }

                public override int WriteTimeout
                {
                    get
                    {
                        throw new NotSupportedException();
                    }
                    set
                    {
                        throw new NotSupportedException();
                    }
                }

                internal BufferViewStream(UploadBuffer buffer, int length)
                {
                    _buffer = buffer;
                    _length = length;
                }

                public override long Seek(long offset, SeekOrigin origin)
                {
                    switch (origin)
                    {
                        case SeekOrigin.Begin:
                            return Position = offset;
                        case SeekOrigin.Current:
                            return Position += offset;
                        case SeekOrigin.End:
                            return Position = Length + offset;
                        default:
                            throw new ArgumentOutOfRangeException("origin");
                    }
                }

                public override int Read(byte[] buffer, int offset, int count)
                {
                    if (_position >= _length)
                    {
                        return 0;
                    }
                    int blockOffset;
                    byte[] block = _buffer.EnsureBlockAtPosition(_position, out blockOffset);
                    int bytesToCopy = Math.Min(Math.Min(count, _length - _position), block.Length - blockOffset);
                    System.Buffer.BlockCopy(block, blockOffset, buffer, offset, bytesToCopy);
                    _position += bytesToCopy;
                    return bytesToCopy;
                }

                public override void SetLength(long value)
                {
                    throw new NotSupportedException();
                }

                public override void Flush()
                {
                    throw new NotSupportedException();
                }

                public override Task FlushAsync(CancellationToken cancellationToken)
                {
                    throw new NotSupportedException();
                }

                public override void Write(byte[] buffer, int offset, int count)
                {
                    throw new NotSupportedException();
                }

                public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
                {
                    throw new NotSupportedException();
                }
            }

            private const int BlockSize = 65536;

            /// <summary>
            /// The upload using this buffer; used to find the chunk size etc.
            /// </summary>
            private readonly ResumableUpload upload;

            /// <summary>
            /// The data in the buffer, divided into blocks each of size (at most) <see cref="F:Google.Apis.Upload.ResumableUpload.UploadBuffer.BlockSize" />.
            /// </summary>
            private readonly byte[][] blocks;

            /// <summary>
            /// The capacity of this buffer; <see cref="M:Google.Apis.Upload.ResumableUpload.UploadBuffer.PopulateFromStreamAsync(System.IO.Stream,System.Threading.CancellationToken)" />
            /// will read until the buffer contains this much data.
            /// </summary>
            public int Capacity
            {
                get;
            }

            /// <summary>
            /// The amount of usable data within the buffer.
            /// </summary>
            public int Length
            {
                get;
                private set;
            }

            public UploadBuffer(ResumableUpload upload, int capacity)
            {
                this.upload = upload;
                Capacity = capacity;
                int blockCount = (capacity + 65536 - 1) / 65536;
                blocks = new byte[blockCount][];
            }

            /// <summary>
            /// Reads from the stream until the stream has run out of data, or the buffer is full.
            /// </summary>
            /// <param name="stream">The stream to read from</param>
            /// <param name="cancellationToken"></param>
            /// <returns>true if the stream is exhausted; false otherwise</returns>
            public async Task<bool> PopulateFromStreamAsync(Stream stream, CancellationToken cancellationToken)
            {
                int bytesLeft = Capacity - Length;
                while (bytesLeft > 0)
                {
                    int blockOffset;
                    byte[] block = EnsureBlockAtPosition(Length, out blockOffset);
                    int readSize = Math.Min(block.Length - blockOffset, upload.BufferSize);
                    int bytesRead = await stream.ReadAsync(block, blockOffset, readSize, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                    if (bytesRead == 0)
                    {
                        return true;
                    }
                    Length += bytesRead;
                    bytesLeft -= bytesRead;
                }
                return false;
            }

            /// <summary>
            /// Resets the length of this buffer to 0, *effectively* discarding the data within it.
            /// (The blocks are actually retained for reuse.)
            /// </summary>
            public void Reset()
            {
                Length = 0;
            }

            /// <summary>
            /// Returns the block that contains the specified offset, creating it if necessary.
            /// </summary>
            /// <param name="bufferOffset">The offset within the buffer to fetch the block for.</param>
            /// <param name="blockOffset">The offset within the returned block corresponding to <paramref name="bufferOffset" /> within the buffer.</param>
            /// <returns>The block for the given position.</returns>
            private byte[] EnsureBlockAtPosition(int bufferOffset, out int blockOffset)
            {
                int blockIndex = bufferOffset / 65536;
                blockOffset = bufferOffset % 65536;
                byte[] block = blocks[blockIndex];
                if (block == null)
                {
                    block = new byte[Math.Min(65536, Capacity - blockIndex * 65536)];
                    blocks[blockIndex] = block;
                }
                return block;
            }

            /// <summary>
            /// Moves any unsent data to the start of this buffer, based on the number of bytes we actually sent,
            /// and the number of bytes the server received.
            /// </summary>
            internal void MoveUnsentDataToStartOfBuffer(long bytesClientSent, long bytesServerReceived)
            {
                int unreceivedBytes = (int)(bytesClientSent - bytesServerReceived);
                int successBytes = GetActualUploadChunkSize() - unreceivedBytes;
                int unsentBytes = Length - successBytes;
                if (unsentBytes != Length)
                {
                    int srcOffset = Length - unsentBytes;
                    int destOffset = 0;
                    int bytesLeft = unsentBytes;
                    while (bytesLeft > 0)
                    {
                        int srcBlockOffset;
                        byte[] srcBlock = EnsureBlockAtPosition(srcOffset, out srcBlockOffset);
                        int destBlockOffset;
                        byte[] destBlock = EnsureBlockAtPosition(destOffset, out destBlockOffset);
                        int bytesToCopy = Math.Min(bytesLeft, Math.Min(srcBlock.Length - srcBlockOffset, destBlock.Length - destBlockOffset));
                        System.Buffer.BlockCopy(srcBlock, srcBlockOffset, destBlock, 0, bytesToCopy);
                        bytesLeft -= bytesToCopy;
                        srcOffset += bytesToCopy;
                        destOffset += bytesToCopy;
                    }
                    Length = unsentBytes;
                }
            }

            /// <summary>
            /// Creates an HttpContent for the data in this buffer, up to <paramref name="contentLength" /> bytes.
            /// </summary>
            /// <param name="contentLength">The length of the content.</param>
            internal HttpContent CreateContent(out int contentLength)
            {
                contentLength = GetActualUploadChunkSize();
                return new StreamContent(new BufferViewStream(this, contentLength), 65536);
            }

            internal void ExecuteInterceptor(StreamInterceptor interceptor, int bytesReceivedFromChunk)
            {
                if (interceptor != null)
                {
                    for (int offset = 0; offset < bytesReceivedFromChunk; offset += 65536)
                    {
                        byte[] block = blocks[offset / 65536];
                        interceptor(block, 0, Math.Min(65536, bytesReceivedFromChunk - offset));
                    }
                }
            }

            /// <summary>
            /// Determines how much data should actually be sent from this buffer.
            /// </summary>
            private int GetActualUploadChunkSize()
            {
                return Math.Min(upload.ChunkSize, Length);
            }
        }

        /// <summary>The class logger.</summary>
        private static readonly ILogger Logger = ApplicationContext.Logger.ForType<ResumableUpload>();

        private const int KB = 1024;

        private const int MB = 1048576;

        /// <summary>Minimum chunk size (except the last one). Default value is 256*KB.</summary>
        public const int MinimumChunkSize = 262144;

        /// <summary>Default chunk size. Default value is 10*MB.</summary>
        public const int DefaultChunkSize = 10485760;

        /// <summary>
        /// Defines how many bytes are read from the input stream in each stream read action. 
        /// The read will continue until we read <see cref="F:Google.Apis.Upload.ResumableUpload.MinimumChunkSize" /> or we reached the end of the stream.
        /// </summary>
        internal int BufferSize = 4096;

        /// <summary>Indicates the stream's size is unknown.</summary>
        private const int UnknownSize = -1;

        /// <summary>Content-Range header value for the body upload of zero length files.</summary>
        private const string ZeroByteContentRangeHeader = "bytes */0";

        /// <summary>
        /// The x-goog-api-client header value used for resumable uploads initiated without any options or an HttpClient.
        /// </summary>
        private static readonly string DefaultGoogleApiClientHeader = new VersionHeaderBuilder().AppendDotNetEnvironment().AppendAssemblyVersion("gdcl", typeof(ResumableUpload)).ToString();

        /// <summary>Change this value ONLY for testing purposes!</summary>
        [VisibleForTestOnly]
        protected int chunkSize = 10485760;

        /// <summary>
        /// Gets the options used to control the resumable upload.
        /// </summary>
        protected ResumableUploadOptions Options
        {
            get;
        }

        /// <summary>
        /// Gets the HTTP client to use to make requests.
        /// </summary>
        internal ConfigurableHttpClient HttpClient
        {
            get;
        }

        /// <summary>Gets or sets the stream to upload.</summary>
        public Stream ContentStream
        {
            get;
        }

        /// <summary>
        /// Gets or sets the length of the steam. Will be <see cref="F:Google.Apis.Upload.ResumableUpload.UnknownSize" /> if the media content length is 
        /// unknown. 
        /// </summary>
        internal long StreamLength
        {
            get;
            set;
        }

        /// <summary>
        /// The buffer used for reading from the stream, to prepare HTTP requests.
        /// This is used for both seekable and non-seekable streams, but in a slightly different way:
        /// with seekable streams, we never reuse any *data* between chunks, just the allocated byte arrays.
        /// For non-seekable streams, if some of the data we sent was not received by the server,
        /// we reuse the data in the buffer.
        /// </summary>
        private UploadBuffer Buffer
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the resumable session URI. 
        /// See https://developers.google.com/drive/manage-uploads#save-session-uri" for more details.
        /// </summary>
        private Uri UploadUri
        {
            get;
            set;
        }

        /// <summary>Gets or sets the amount of bytes the server had received so far.</summary>
        private long BytesServerReceived
        {
            get;
            set;
        }

        /// <summary>Gets or sets the amount of bytes the client had sent so far.</summary>
        private long BytesClientSent
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the size of each chunk sent to the server.
        /// Chunks (except the last chunk) must be a multiple of <see cref="F:Google.Apis.Upload.ResumableUpload.MinimumChunkSize" /> to be compatible with 
        /// Google upload servers.
        /// </summary>
        public int ChunkSize
        {
            get
            {
                return chunkSize;
            }
            set
            {
                if (value < 262144)
                {
                    throw new ArgumentOutOfRangeException("ChunkSize");
                }
                chunkSize = value;
            }
        }

        /// <summary>
        /// Interceptor used to propagate data successfully uploaded on each chunk.
        /// </summary>
        public StreamInterceptor UploadStreamInterceptor
        {
            get;
            set;
        }

        /// <summary>
        /// Current state of progress of the upload.
        /// </summary>
        /// <seealso cref="E:Google.Apis.Upload.ResumableUpload.ProgressChanged" />
        private ResumableUploadProgress Progress
        {
            get;
            set;
        }

        /// <summary>Event called whenever the progress of the upload changes.</summary>
        public event Action<IUploadProgress> ProgressChanged;

        /// <summary>
        /// Event called when an UploadUri is created. 
        /// Not needed if the application program will not support resuming after a program restart.
        /// </summary>
        /// <remarks>
        /// Within the event, persist the UploadUri to storage.
        /// It is strongly recommended that the full path filename (or other media identifier) is also stored so that it can be compared to the current open filename (media) upon restart.
        /// </remarks>
        public event Action<IUploadSessionData> UploadSessionData;

        /// <summary>
        /// Creates a <see cref="T:Google.Apis.Upload.ResumableUpload" /> instance.
        /// </summary>
        /// <param name="contentStream">The data to be uploaded. Must not be null.</param>
        /// <param name="options">The options for the upload operation. May be null.</param>
        protected ResumableUpload(Stream contentStream, ResumableUploadOptions options)
        {
            contentStream.ThrowIfNull("contentStream");
            ContentStream = contentStream;
            StreamLength = (ContentStream.CanSeek ? ContentStream.Length : (-1));
            HttpClient = (options?.ConfigurableHttpClient ?? new HttpClientFactory().CreateHttpClient(new CreateHttpClientArgs
            {
                ApplicationName = "ResumableUpload",
                GZipEnabled = true,
                GoogleApiClientHeader = DefaultGoogleApiClientHeader
            }));
            Options = options;
        }

        /// <summary>
        /// Creates a <see cref="T:Google.Apis.Upload.ResumableUpload" /> instance for a resumable upload session which has already been initiated.
        /// </summary>
        /// <remarks>
        /// See https://cloud.google.com/storage/docs/json_api/v1/how-tos/resumable-upload#start-resumable for more information about initiating
        /// resumable upload sessions and saving the session URI, or upload URI.
        /// </remarks>
        /// <param name="uploadUri">The session URI of the resumable upload session. Must not be null.</param>
        /// <param name="contentStream">The data to be uploaded. Must not be null.</param>
        /// <param name="options">The options for the upload operation. May be null.</param>
        /// <returns>The instance which can be used to upload the specified content.</returns>
        public static ResumableUpload CreateFromUploadUri(Uri uploadUri, Stream contentStream, ResumableUploadOptions options = null)
        {
            uploadUri.ThrowIfNull("uploadUri");
            return new InitiatedResumableUpload(uploadUri, contentStream, options);
        }

        /// <summary>
        /// Updates the current progress and call the <see cref="E:Google.Apis.Upload.ResumableUpload.ProgressChanged" /> event to notify listeners.
        /// </summary>
        private void UpdateProgress(ResumableUploadProgress progress)
        {
            Progress = progress;
            this.ProgressChanged?.Invoke(progress);
        }

        /// <summary>
        /// Get the current progress state.
        /// </summary>
        /// <returns>An IUploadProgress describing the current progress of the upload.</returns>
        /// <seealso cref="E:Google.Apis.Upload.ResumableUpload.ProgressChanged" />
        public IUploadProgress GetProgress()
        {
            return Progress;
        }

        /// <summary>
        /// Send data (UploadUri) to application so it can store it to persistent storage.
        /// </summary>
        private void SendUploadSessionData(ResumeableUploadSessionData sessionData)
        {
            this.UploadSessionData?.Invoke(sessionData);
        }

        /// <summary>
        /// Uploads the content to the server. This method is synchronous and will block until the upload is completed.
        /// </summary>
        /// <remarks>
        /// In case the upload fails the <see cref="P:Google.Apis.Upload.IUploadProgress.Exception" /> will contain the exception that
        /// cause the failure.
        /// </remarks>
        public IUploadProgress Upload()
        {
            return UploadAsync(CancellationToken.None).Result;
        }

        /// <summary>Uploads the content asynchronously to the server.</summary>
        public Task<IUploadProgress> UploadAsync()
        {
            return UploadAsync(CancellationToken.None);
        }

        /// <summary>Uploads the content to the server using the given cancellation token.</summary>
        /// <remarks>
        /// In case the upload fails <see cref="P:Google.Apis.Upload.IUploadProgress.Exception" /> will contain the exception that
        /// cause the failure. The only exception which will be thrown is 
        /// <see cref="T:System.Threading.Tasks.TaskCanceledException" /> which indicates that the task was canceled.
        /// </remarks>
        /// <param name="cancellationToken">A cancellation token to cancel operation.</param>
        public async Task<IUploadProgress> UploadAsync(CancellationToken cancellationToken)
        {
            BytesServerReceived = 0L;
            UpdateProgress(new ResumableUploadProgress(UploadStatus.Starting, 0L));
            try
            {
                UploadUri = await InitiateSessionAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
                if (ContentStream.CanSeek)
                {
                    SendUploadSessionData(new ResumeableUploadSessionData(UploadUri));
                }
                Logger.Debug("MediaUpload[{0}] - Start uploading...", UploadUri);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MediaUpload - Exception occurred while initializing the upload");
                UpdateProgress(new ResumableUploadProgress(ex, BytesServerReceived));
                return Progress;
            }
            return await UploadCoreAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <summary>
        /// Resumes the upload from the last point it was interrupted. 
        /// Use when resuming and the program was not restarted.
        /// </summary>
        public IUploadProgress Resume()
        {
            return ResumeAsync(null, CancellationToken.None).Result;
        }

        /// <summary>
        /// Resumes the upload from the last point it was interrupted. 
        /// Use when the program was restarted and you wish to resume the upload that was in progress when the program was halted. 
        /// Implemented only for ContentStreams where .CanSeek is True.
        /// </summary>
        /// <remarks>
        /// In your application's UploadSessionData Event Handler, store UploadUri.AbsoluteUri property value (resumable session URI string value)
        /// to persistent storage for use with Resume() or ResumeAsync() upon a program restart.
        /// It is strongly recommended that the FullPathFilename of the media file that is being uploaded is saved also so that a subsequent execution of the
        /// program can compare the saved FullPathFilename value to the FullPathFilename of the media file that it has opened for uploading.
        /// You do not need to seek to restart point in the ContentStream file.
        /// </remarks>
        /// <param name="uploadUri">VideosResource.InsertMediaUpload UploadUri property value that was saved to persistent storage during a prior execution.</param>
        public IUploadProgress Resume(Uri uploadUri)
        {
            return ResumeAsync(uploadUri, CancellationToken.None).Result;
        }

        /// <summary>
        /// Asynchronously resumes the upload from the last point it was interrupted.
        /// </summary>
        /// <remarks>
        /// You do not need to seek to restart point in the ContentStream file.
        /// </remarks>
        public Task<IUploadProgress> ResumeAsync()
        {
            return ResumeAsync(null, CancellationToken.None);
        }

        /// <summary>
        /// Asynchronously resumes the upload from the last point it was interrupted. 
        /// Use when resuming and the program was not restarted.
        /// </summary>
        /// <remarks>
        /// You do not need to seek to restart point in the ContentStream file.
        /// </remarks>
        /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
        public Task<IUploadProgress> ResumeAsync(CancellationToken cancellationToken)
        {
            return ResumeAsync(null, cancellationToken);
        }

        /// <summary>
        /// Asynchronously resumes the upload from the last point it was interrupted. 
        /// Use when resuming and the program was restarted.
        /// Implemented only for ContentStreams where .CanSeek is True.
        /// </summary>
        /// <remarks>
        /// In your application's UploadSessionData Event Handler, store UploadUri.AbsoluteUri property value (resumable session URI string value)
        /// to persistent storage for use with Resume() or ResumeAsync() upon a program restart.
        /// It is strongly recommended that the FullPathFilename of the media file that is being uploaded is saved also so that a subsequent execution of the
        /// program can compare the saved FullPathFilename value to the FullPathFilename of the media file that it has opened for uploading.
        /// You do not need to seek to restart point in the ContentStream file.
        /// </remarks>
        /// <param name="uploadUri">VideosResource.InsertMediaUpload UploadUri property value that was saved to persistent storage during a prior execution.</param>
        public Task<IUploadProgress> ResumeAsync(Uri uploadUri)
        {
            return ResumeAsync(uploadUri, CancellationToken.None);
        }

        /// <summary>
        /// Asynchronously resumes the upload from the last point it was interrupted. 
        /// Use when the program was restarted and you wish to resume the upload that was in progress when the program was halted.
        /// Implemented only for ContentStreams where .CanSeek is True.
        /// </summary>
        /// <remarks>
        /// In your application's UploadSessionData Event Handler, store UploadUri.AbsoluteUri property value (resumable session URI string value)
        /// to persistent storage for use with Resume() or ResumeAsync() upon a program restart.
        /// It is strongly recommended that the FullPathFilename of the media file that is being uploaded is saved also so that a subsequent execution of the
        /// program can compare the saved FullPathFilename value to the FullPathFilename of the media file that it has opened for uploading.
        /// You do not need to seek to restart point in the ContentStream file.
        /// </remarks>
        /// <param name="uploadUri">VideosResource.InsertMediaUpload UploadUri property value that was saved to persistent storage during a prior execution.</param>
        /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
        public async Task<IUploadProgress> ResumeAsync(Uri uploadUri, CancellationToken cancellationToken)
        {
            if (uploadUri != null)
            {
                if (!ContentStream.CanSeek)
                {
                    throw new NotImplementedException("Resume after program restart not allowed when ContentStream.CanSeek is false");
                }
                Logger.Info("Resuming after program restart: UploadUri={0}", uploadUri);
                UploadUri = uploadUri;
            }
            if (UploadUri == null)
            {
                Logger.Info("There isn't any upload in progress, so starting to upload again");
                return await UploadAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
            }
            string range = string.Format("bytes */{0}", (StreamLength < 0) ? "*" : StreamLength.ToString());
            HttpRequestMessage request = new RequestBuilder
            {
                BaseUri = UploadUri,
                Method = "PUT"
            }.CreateRequest();
            request.SetEmptyContent().Headers.Add("Content-Range", range);
            try
            {
                new ServerErrorCallback(this).AddToRequest(request);
                if (await HandleResponse(await HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false))
                {
                    UpdateProgress(new ResumableUploadProgress(UploadStatus.Completed, BytesServerReceived));
                    return Progress;
                }
            }
            catch (TaskCanceledException ex2)
            {
                Logger.Error(ex2, "MediaUpload[{0}] - Task was canceled", UploadUri);
                UpdateProgress(new ResumableUploadProgress(ex2, BytesServerReceived));
                throw ex2;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MediaUpload[{0}] - Exception occurred while resuming uploading media", UploadUri);
                UpdateProgress(new ResumableUploadProgress(ex, BytesServerReceived));
                return Progress;
            }
            return await UploadCoreAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <summary>The core logic for uploading a stream. It is used by the upload and resume methods.</summary>
        private async Task<IUploadProgress> UploadCoreAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!(await SendNextChunkAsync(ContentStream, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
                {
                    UpdateProgress(new ResumableUploadProgress(UploadStatus.Uploading, BytesServerReceived));
                }
                UpdateProgress(new ResumableUploadProgress(UploadStatus.Completed, BytesServerReceived));
            }
            catch (TaskCanceledException ex2)
            {
                Logger.Error(ex2, "MediaUpload[{0}] - Task was canceled", UploadUri);
                UpdateProgress(new ResumableUploadProgress(ex2, BytesServerReceived));
                throw ex2;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MediaUpload[{0}] - Exception occurred while uploading media", UploadUri);
                UpdateProgress(new ResumableUploadProgress(ex, BytesServerReceived));
            }
            return Progress;
        }

        /// <summary>
        /// Initiates the resumable upload session and returns the session URI, or upload URI.
        /// See https://developers.google.com/drive/manage-uploads#start-resumable and
        /// https://cloud.google.com/storage/docs/json_api/v1/how-tos/resumable-upload#start-resumable for more information.
        /// </summary>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>
        /// The task containing the session URI to use for the resumable upload.
        /// </returns>
        public abstract Task<Uri> InitiateSessionAsync(CancellationToken cancellationToken = default(CancellationToken));

        /// <summary>
        /// Process a response from the final upload chunk call.
        /// </summary>
        /// <param name="httpResponse">The response body from the final uploaded chunk.</param>
        protected virtual void ProcessResponse(HttpResponseMessage httpResponse)
        {
        }

        /// <summary>Uploads the next chunk of data to the server.</summary>
        /// <returns><c>True</c> if the entire media has been completely uploaded.</returns>
        protected async Task<bool> SendNextChunkAsync(Stream stream, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            HttpRequestMessage request = new RequestBuilder
            {
                BaseUri = UploadUri,
                Method = "PUT"
            }.CreateRequest();
            new ServerErrorCallback(this).AddToRequest(request);
            await (ContentStream.CanSeek ? PrepareBufferKnownSizeAsync(stream, cancellationToken) : PrepareBufferUnknownSizeAsync(stream, cancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
            int contentLength;
            HttpContent content = Buffer.CreateContent(out contentLength);
            content.Headers.Add("Content-Range", GetContentRangeHeader(BytesServerReceived, contentLength));
            request.Content = content;
            BytesClientSent = BytesServerReceived + contentLength;
            Logger.Debug("MediaUpload[{0}] - Sending bytes={1}-{2}", UploadUri, BytesServerReceived, BytesClientSent - 1);
            long bytesServerReceivedBefore = BytesServerReceived;
            bool num = await HandleResponse(await HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
            int bytesReceivedFromChunk = (int)(BytesServerReceived - bytesServerReceivedBefore);
            Buffer.ExecuteInterceptor(UploadStreamInterceptor, bytesReceivedFromChunk);
            if (num)
            {
                Buffer = null;
            }
            return num;
        }

        /// <summary>Handles a media upload HTTP response.</summary>
        /// <returns><c>True</c> if the entire media has been completely uploaded.</returns>
        private async Task<bool> HandleResponse(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                MediaCompleted(response);
                return true;
            }
            if (response.StatusCode == (HttpStatusCode)308)
            {
                string range = response.Headers.FirstOrDefault((KeyValuePair<string, IEnumerable<string>> x) => x.Key.Equals("range", StringComparison.OrdinalIgnoreCase)).Value?.First();
                BytesServerReceived = GetNextByte(range);
                Logger.Debug("MediaUpload[{0}] - {1} Bytes were sent successfully", UploadUri, BytesServerReceived);
                return false;
            }
            throw await ExceptionForResponseAsync(response).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <summary>
        /// Creates a <see cref="T:Google.GoogleApiException" /> instance using the error response from the server.
        /// </summary>
        /// <param name="response">The error response.</param>
        /// <returns>An exception which can be thrown by the caller.</returns>
        protected Task<GoogleApiException> ExceptionForResponseAsync(HttpResponseMessage response)
        {
            return MediaApiErrorHandling.ExceptionForResponseAsync(Options?.Serializer, Options?.ServiceName, response);
        }

        /// <summary>A callback when the media was uploaded successfully.</summary>
        private void MediaCompleted(HttpResponseMessage response)
        {
            Logger.Debug("MediaUpload[{0}] - media was uploaded successfully", UploadUri);
            ProcessResponse(response);
            BytesServerReceived = StreamLength;
        }

        /// <summary>Prepares the given request with the next chunk in case the steam length is unknown.</summary>
        private async Task PrepareBufferUnknownSizeAsync(Stream stream, CancellationToken cancellationToken)
        {
            if (Buffer == null)
            {
                Buffer = new UploadBuffer(this, ChunkSize + 1);
            }
            else
            {
                Buffer.MoveUnsentDataToStartOfBuffer(BytesClientSent, BytesServerReceived);
            }
            if (await Buffer.PopulateFromStreamAsync(stream, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
            {
                StreamLength = BytesServerReceived + Buffer.Length;
            }
        }

        /// <summary>Prepares the given request with the next chunk in case the steam length is known.</summary>
        private async Task PrepareBufferKnownSizeAsync(Stream stream, CancellationToken cancellationToken)
        {
            if (Buffer == null)
            {
                Buffer = new UploadBuffer(this, ChunkSize);
            }
            else
            {
                Buffer.Reset();
            }
            if (stream.Position != BytesServerReceived)
            {
                stream.Position = BytesServerReceived;
            }
            await Buffer.PopulateFromStreamAsync(stream, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        /// <summary>Returns the next byte index need to be sent.</summary>
        private long GetNextByte(string range)
        {
            if (range != null)
            {
                return long.Parse(range.Substring(range.IndexOf('-') + 1)) + 1;
            }
            return 0L;
        }

        /// <summary>
        /// Build a content range header of the form: "bytes X-Y/T" where:
        /// <list type="">
        /// <item>X is the first byte being sent.</item>
        /// <item>Y is the last byte in the range being sent (inclusive).</item>
        /// <item>T is the total number of bytes in the range or * for unknown size.</item>
        /// </list>
        /// </summary>
        /// <remarks>
        /// See: RFC2616 HTTP/1.1, Section 14.16 Header Field Definitions, Content-Range
        /// http://www.w3.org/Protocols/rfc2616/rfc2616-sec14.html#sec14.16
        /// </remarks>
        /// <param name="chunkStart">Start of the chunk.</param>
        /// <param name="chunkSize">Size of the chunk being sent.</param>
        /// <returns>The content range header value.</returns>
        private string GetContentRangeHeader(long chunkStart, long chunkSize)
        {
            string strLength = (StreamLength < 0) ? "*" : StreamLength.ToString();
            if (chunkStart == 0L && chunkSize == 0L && StreamLength == 0L)
            {
                return "bytes */0";
            }
            long chunkEnd = chunkStart + chunkSize - 1;
            return $"bytes {chunkStart}-{chunkEnd}/{strLength}";
        }
    }
    /// <summary>
    /// Media upload which uses Google's resumable media upload protocol to upload data.
    /// </summary>
    /// <remarks>
    /// See: https://developers.google.com/drive/manage-uploads#resumable for more information on the protocol.
    /// </remarks>
    /// <typeparam name="TRequest">
    /// The type of the body of this request. Generally this should be the metadata related to the content to be 
    /// uploaded. Must be serializable to/from JSON.
    /// </typeparam>
    public class ResumableUpload<TRequest> : ResumableUpload
    {
        /// <summary>Payload description headers, describing the content itself.</summary>
        private const string PayloadContentTypeHeader = "X-Upload-Content-Type";

        /// <summary>Payload description headers, describing the content itself.</summary>
        private const string PayloadContentLengthHeader = "X-Upload-Content-Length";

        /// <summary>Specify the type of this upload (this class supports resumable only).</summary>
        private const string UploadType = "uploadType";

        /// <summary>The uploadType parameter value for resumable uploads.</summary>
        private const string Resumable = "resumable";

        /// <summary>Gets or sets the service.</summary>
        public IClientService Service
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets or sets the path of the method (combined with
        /// <see cref="P:Google.Apis.Services.IClientService.BaseUri" />) to produce 
        /// absolute Uri. 
        /// </summary>
        public string Path
        {
            get;
            private set;
        }

        /// <summary>Gets or sets the HTTP method of this upload (used to initialize the upload).</summary>
        public string HttpMethod
        {
            get;
            private set;
        }

        /// <summary>Gets or sets the stream's Content-Type.</summary>
        public string ContentType
        {
            get;
            private set;
        }

        /// <summary>Gets or sets the body of this request.</summary>
        public TRequest Body
        {
            get;
            set;
        }

        /// <summary>
        /// Create a resumable upload instance with the required parameters.
        /// </summary>
        /// <param name="service">The client service.</param>
        /// <param name="path">The path for this media upload method.</param>
        /// <param name="httpMethod">The HTTP method to start this upload.</param>
        /// <param name="contentStream">The stream containing the content to upload.</param>
        /// <param name="contentType">Content type of the content to be uploaded. Some services
        /// may allow this to be null; others require a content type to be specified and will
        /// fail when the upload is started if the value is null.</param>
        /// <remarks>
        /// Caller is responsible for maintaining the <paramref name="contentStream" /> open until the upload is 
        /// completed.
        /// Caller is responsible for closing the <paramref name="contentStream" />.
        /// </remarks>
        protected ResumableUpload(IClientService service, string path, string httpMethod, Stream contentStream, string contentType)
            : base(contentStream, new ResumableUploadOptions
            {
                HttpClient = service.HttpClient,
                Serializer = service.Serializer,
                ServiceName = service.Name
            })
        {
            service.ThrowIfNull("service");
            path.ThrowIfNull("path");
            httpMethod.ThrowIfNullOrEmpty("httpMethod");
            contentStream.ThrowIfNull("contentStream");
            Service = service;
            Path = path;
            HttpMethod = httpMethod;
            ContentType = contentType;
        }

        /// <inheritdoc />
        public override async Task<Uri> InitiateSessionAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            HttpRequestMessage request = CreateInitializeRequest();
            base.Options?.ModifySessionInitiationRequest?.Invoke(request);
            HttpResponseMessage response = await Service.HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
            if (!response.IsSuccessStatusCode)
            {
                throw await ExceptionForResponseAsync(response).ConfigureAwait(continueOnCapturedContext: false);
            }
            return response.Headers.Location;
        }

        /// <summary>Creates a request to initialize a request.</summary>
        private HttpRequestMessage CreateInitializeRequest()
        {
            RequestBuilder builder = new RequestBuilder
            {
                BaseUri = new Uri(Service.BaseUri),
                Path = Path,
                Method = HttpMethod
            };
            builder.AddParameter(RequestParameterType.Query, "key", Service.ApiKey);
            builder.AddParameter(RequestParameterType.Query, "uploadType", "resumable");
            SetAllPropertyValues(builder);
            HttpRequestMessage request = builder.CreateRequest();
            if (ContentType != null)
            {
                request.Headers.Add("X-Upload-Content-Type", ContentType);
            }
            if (base.ContentStream.CanSeek)
            {
                request.Headers.Add("X-Upload-Content-Length", base.StreamLength.ToString());
            }
            Service.SetRequestSerailizedContent(request, Body);
            return request;
        }

        /// <summary>
        /// Reflectively enumerate the properties of this object looking for all properties containing the 
        /// RequestParameterAttribute and copy their values into the request builder.
        /// </summary>
        private void SetAllPropertyValues(RequestBuilder requestBuilder)
        {
            PropertyInfo[] properties = GetType().GetProperties();
            foreach (PropertyInfo property in properties)
            {
                RequestParameterAttribute attribute = Utilities.GetCustomAttribute<RequestParameterAttribute>(property);
                if (attribute == null)
                {
                    continue;
                }
                string name = attribute.Name ?? property.Name.ToLower();
                object value = property.GetValue(this, null);
                if (value != null)
                {
                    IEnumerable valueAsEnumerable = value as IEnumerable;
                    if (!(value is string) && valueAsEnumerable != null)
                    {
                        foreach (object elem in valueAsEnumerable)
                        {
                            requestBuilder.AddParameter(attribute.Type, name, Utilities.ConvertToString(elem));
                        }
                    }
                    else
                    {
                        requestBuilder.AddParameter(attribute.Type, name, Utilities.ConvertToString(value));
                    }
                }
            }
        }
    }
    /// <summary>
    /// Media upload which uses Google's resumable media upload protocol to upload data.
    /// The version with two types contains both a request object and a response object.
    /// </summary>
    /// <remarks>
    /// See: https://developers.google.com/gdata/docs/resumable_upload for
    /// information on the protocol.
    /// </remarks>
    /// <typeparam name="TRequest">
    /// The type of the body of this request. Generally this should be the metadata related 
    /// to the content to be uploaded. Must be serializable to/from JSON.
    /// </typeparam>
    /// <typeparam name="TResponse">
    /// The type of the response body.
    /// </typeparam>
    public class ResumableUpload<TRequest, TResponse> : ResumableUpload<TRequest>
    {
        /// <summary>
        /// The response body.
        /// </summary>
        /// <remarks>
        /// This property will be set during upload. The <see cref="E:Google.Apis.Upload.ResumableUpload`2.ResponseReceived" /> event
        /// is triggered when this has been set.
        /// </remarks>
        public TResponse ResponseBody
        {
            get;
            private set;
        }

        /// <summary>Event which is called when the response metadata is processed.</summary>
        public event Action<TResponse> ResponseReceived;

        /// <summary>
        /// Create a resumable upload instance with the required parameters.
        /// </summary>
        /// <param name="service">The client service.</param>
        /// <param name="path">The path for this media upload method.</param>
        /// <param name="httpMethod">The HTTP method to start this upload.</param>
        /// <param name="contentStream">The stream containing the content to upload.</param>
        /// <param name="contentType">Content type of the content to be uploaded.</param>
        /// <remarks>
        /// Considerations regarding <paramref name="contentStream" />:
        /// <list type="bullet">
        /// <item><description>
        /// If <paramref name="contentStream" /> is seekable, then the stream position will be reset to
        /// <c>0</c> before reading commences. If <paramref name="contentStream" /> is not
        /// seekable, then it will be read from its current position.
        /// </description></item>
        /// <item><description>
        /// Caller is responsible for maintaining the <paramref name="contentStream" /> open until the 
        /// upload is completed.
        /// </description></item>
        /// <item><description>
        /// Caller is responsible for closing the <paramref name="contentStream" />.
        /// </description></item>
        /// </list>
        /// </remarks>
        protected ResumableUpload(IClientService service, string path, string httpMethod, Stream contentStream, string contentType)
            : base(service, path, httpMethod, contentStream, contentType)
        {
        }

        /// <summary>Process the response body </summary>
        protected override void ProcessResponse(HttpResponseMessage response)
        {
            base.ProcessResponse(response);
            ResponseBody = base.Service.DeserializeResponse<TResponse>(response).Result;
            this.ResponseReceived?.Invoke(ResponseBody);
        }
    }
}
