using System;

namespace Google.Apis.Upload
{
    /// <summary>
    /// Interface reporting upload progress.
    /// </summary>
    public interface IUploadProgress
    {
        /// <summary>
        /// Gets the current status of the upload
        /// </summary>
        UploadStatus Status
        {
            get;
        }

        /// <summary>
        /// Gets the approximate number of bytes sent to the server.
        /// </summary>
        long BytesSent
        {
            get;
        }

        /// <summary>
        /// Gets an exception if one occurred.
        /// </summary>
        Exception Exception
        {
            get;
        }
    }
}
