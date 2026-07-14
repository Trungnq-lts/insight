namespace Google.Apis.Upload
{
    /// <summary>
    /// Enum to communicate the status of an upload for progress reporting.
    /// </summary>
    public enum UploadStatus
    {
        /// <summary>
        /// The upload has not started.
        /// </summary>
        NotStarted,
        /// <summary>
        /// The upload is initializing.
        /// </summary>
        Starting,
        /// <summary>
        /// Data is being uploaded.
        /// </summary>
        Uploading,
        /// <summary>
        /// The upload completed successfully.
        /// </summary>
        Completed,
        /// <summary>
        /// The upload failed.
        /// </summary>
        Failed
    }
}
