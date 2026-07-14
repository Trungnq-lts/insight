using System;

namespace Google.Apis.Download
{
    /// <summary>Reports download progress.</summary>
    public interface IDownloadProgress
    {
        /// <summary>Gets the current status of the upload.</summary>
        DownloadStatus Status
        {
            get;
        }

        /// <summary>Gets the number of bytes received from the server.</summary>
        long BytesDownloaded
        {
            get;
        }

        /// <summary>Gets an exception if one occurred.</summary>
        Exception Exception
        {
            get;
        }
    }
}
