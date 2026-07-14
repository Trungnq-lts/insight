namespace Google.Apis.Logging
{
    /// <summary>
    /// The supported logging levels.
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// A value lower than all logging levels.
        /// </summary>
        All = 0,
        /// <summary>
        /// Debug logging.
        /// </summary>
        Debug = 100,
        /// <summary>
        /// Info logging.
        /// </summary>
        Info = 200,
        /// <summary>
        /// Warning logging.
        /// </summary>
        Warning = 300,
        /// <summary>
        /// Error logging.
        /// </summary>
        Error = 400,
        /// <summary>
        /// A value higher than all logging levels.
        /// </summary>
        None = 1000
    }
}
