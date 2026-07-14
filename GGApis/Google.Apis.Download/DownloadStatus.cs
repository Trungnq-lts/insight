namespace Google.Apis.Download
{
    /// <summary>Enum which represents the status of the current download.</summary>
    public enum DownloadStatus
    {
        /// <summary>The download has not started.</summary>
        NotStarted,
        /// <summary>Data is being downloaded.</summary>
        Downloading,
        /// <summary>The download was completed successfully.</summary>
        Completed,
        /// <summary>The download failed.</summary>
        Failed
    }
}
