namespace Google.Apis.Http
{
    /// <summary> 
    /// HTTP client initializer for changing the default behavior of HTTP client. 
    /// Use this initializer to change default values like timeout and number of tries. 
    /// You can also set different handlers and interceptors like <see cref="T:Google.Apis.Http.IHttpUnsuccessfulResponseHandler" />s, 
    /// <see cref="T:Google.Apis.Http.IHttpExceptionHandler" />s and <see cref="T:Google.Apis.Http.IHttpExecuteInterceptor" />s.
    /// </summary>
    public interface IConfigurableHttpClientInitializer
    {
        /// <summary>Initializes a HTTP client after it was created.</summary>
        void Initialize(ConfigurableHttpClient httpClient);
    }
}
