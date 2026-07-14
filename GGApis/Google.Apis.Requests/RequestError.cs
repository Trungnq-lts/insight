using Google.Apis.Util;
using System.Collections.Generic;
using System.Text;

namespace Google.Apis.Requests
{
    /// <summary>
    /// Collection of server errors
    /// </summary>
    public class RequestError
    {
        /// <summary>
        /// Enumeration of known error codes which may occur during a request.
        /// </summary>
        public enum ErrorCodes
        {
            /// <summary>
            /// The ETag condition specified caused the ETag verification to fail. 
            /// Depending on the ETagAction of the request this either means that a change to the object has been
            /// made on the server, or that the object in question is still the same and has not been changed.
            /// </summary>
            ETagConditionFailed = 412
        }

        /// <summary>
        /// Contains a list of all errors
        /// </summary>
        public IList<SingleError> Errors
        {
            get;
            set;
        }

        /// <summary>
        /// The error code returned
        /// </summary>
        public int Code
        {
            get;
            set;
        }

        /// <summary>
        /// The error message returned
        /// </summary>
        public string Message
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
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(GetType().FullName).Append(Message).AppendFormat(" [{0}]", Code)
                .AppendLine();
            if (Errors.IsNullOrEmpty())
            {
                sb.AppendLine("No individual errors");
            }
            else
            {
                sb.AppendLine("Errors [");
                foreach (SingleError err in Errors)
                {
                    sb.Append('\t').AppendLine(err.ToString());
                }
                sb.AppendLine("]");
            }
            return sb.ToString();
        }
    }
}
