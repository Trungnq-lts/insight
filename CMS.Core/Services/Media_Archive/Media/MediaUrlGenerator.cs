using CMS.Core.Extensions;
using System.Globalization;

namespace CMS.Core.Services.Media
{
	public partial class MediaUrlGenerator : IMediaUrlGenerator
    {

        private readonly string _host;
        private readonly string _appPath;
		private readonly string _fallbackImageFileName;

		private static readonly string _processedImagesRootPath;
        private static readonly string _fallbackImagesRootPath;		

		static MediaUrlGenerator()
        {
			_processedImagesRootPath = "media4/"; // MediaFileSystem.GetMediaPublicPath(); // TODO: (mm) change
            _fallbackImagesRootPath = "content/images/";
        }

        public MediaUrlGenerator(
			MediaSettings mediaSettings)
        {
			string appPath = "/";

			if (mediaSettings.AutoGenerateAbsoluteUrls)
			{
				_host = "//{0}".FormatInvariant(appPath);
			}
			else
			{
				_host = appPath;
			}

			_host = _host.EmptyNull().EnsureEndsWith("/");
			_appPath = appPath.EnsureEndsWith("/");
			_fallbackImageFileName = "default-image.png";
		}

		public static string FallbackImagesRootPath
		{
			get { return _fallbackImagesRootPath; }
		}

		public virtual string GenerateUrl(
            MediaFileInfo file,
            ProcessImageQuery imageQuery,
            string host = null,
            bool doFallback = true)
		{
            string path;

            // Build virtual path with pattern "media/{id}/{album}/{dir}/{NameWithExt}"
            if (file?.Path != null)
            {
				path = _processedImagesRootPath + file.Id.ToString(CultureInfo.InvariantCulture) + "/" + file.Path;
			}
            else if (doFallback)
            {
				path = _processedImagesRootPath + "0/" + _fallbackImageFileName;
			}
			else
			{
				return null;
			}

			if (host == null)
			{
				host = _host;
			}
			else if (host == string.Empty)
			{
				host = _appPath;
			}
			else
			{
				host = host.EnsureEndsWith("/");
			}

			var url = host;

			// Strip leading "/", the host/apppath has this already
			if (path[0] == '/')
			{
				path = path.Substring(1);
			}

			// Append media path
			url += path;

			// Append query
			var query = imageQuery?.ToString(false);
			if (query != null && query.Length > 0)
			{
				url += query;
			}

			return url;
		}
	}
}
