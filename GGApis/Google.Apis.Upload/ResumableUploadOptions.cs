using Google.Apis.Http;
using System;
using System.Net.Http;

namespace Google.Apis.Upload
{
    /// <summary>
    /// Options for <see cref="T:Google.Apis.Upload.ResumableUpload" /> operations.
    /// </summary>
    public sealed class ResumableUploadOptions
    {
        /// <summary>
        /// Gets or sets the HTTP client to use when starting the upload sessions and uploading data.
        /// </summary>
        public HttpClient HttpClient
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the callback for modifying the session initiation request.
        /// See https://cloud.google.com/storage/docs/json_api/v1/how-tos/resumable-upload#start-resumable for more information.
        /// </summary>
        /// <remarks>
        /// Note: If these options are used with a <see cref="T:Google.Apis.Upload.ResumableUpload" /> created using <see cref="M:Google.Apis.Upload.ResumableUpload.CreateFromUploadUri(System.Uri,System.IO.Stream,Google.Apis.Upload.ResumableUploadOptions)" />,
        /// this property will be ignored as the session has already been initiated.
        /// </remarks>
        public Action<HttpRequestMessage> ModifySessionInitiationRequest
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the serializer to use when parsing error responses.
        /// </summary>
        public ISerializer Serializer
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the name of the service performing the upload.
        /// </summary>
        /// <remarks>
        /// This will be used to set the <see cref="P:Google.GoogleApiException.ServiceName" /> in the event of an error.
        /// </remarks>
        public string ServiceName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets the <see cref="P:Google.Apis.Upload.ResumableUploadOptions.HttpClient" /> as a <see cref="T:Google.Apis.Http.ConfigurableHttpClient" /> if it is an instance of one.
        /// </summary>
        internal ConfigurableHttpClient ConfigurableHttpClient => HttpClient as ConfigurableHttpClient;
    }
}
