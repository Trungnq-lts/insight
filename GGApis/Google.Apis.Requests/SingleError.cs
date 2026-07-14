namespace Google.Apis.Requests
{
    /// <summary>
    /// A single server error
    /// </summary>
    public class SingleError
    {
        /// <summary>
        /// The domain in which the error occured
        /// </summary>
        public string Domain
        {
            get;
            set;
        }

        /// <summary>
        /// The reason the error was thrown
        /// </summary>
        public string Reason
        {
            get;
            set;
        }

        /// <summary>
        /// The error message
        /// </summary>
        public string Message
        {
            get;
            set;
        }

        /// <summary>
        /// Type of the location
        /// </summary>
        public string LocationType
        {
            get;
            set;
        }

        /// <summary>
        /// Location where the error was thrown
        /// </summary>
        public string Location
        {
            get;
            set;
        }

        /// <summary>
        /// Returns a string summary of this error
        /// </summary>
        /// <returns>A string summary of this error</returns>
        public override string ToString()
        {
            return $"Message[{Message}] Location[{Location} - {LocationType}] Reason[{Reason}] Domain[{Domain}]";
        }
    }
}
