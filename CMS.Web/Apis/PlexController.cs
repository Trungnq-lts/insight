using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Plex.Api;
using Plex.Api.Api;
using Plex.Api.Models;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class PlexController : BaseApiController
    {
        private readonly IPlexClient _plexApi;
        private readonly IApiService _plex;
        private readonly IPlexRequestsHttpClient _plexRequestsHttpClient;

        public PlexController(IPlexClient plexApi,
            IApiService plex,
            IPlexRequestsHttpClient plexRequestsHttpClient
            )
        {
            _plexApi = plexApi;
            _plex = plex;
            _plexRequestsHttpClient = plexRequestsHttpClient;
        }

        [ProducesResponseType(typeof(PagedResult<XaPhuongDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{metaId}")]
        public async Task<IActionResult> Test(string metaId)
        {
            User user = await _plexApi
                .SignIn("tranquangkhanh92@gmail.com", "khanh123");

            var servers = await _plexApi.GetServers(user.AuthenticationToken);
            var libraries = await _plexApi.GetLibraries(servers[0].AccessToken, servers[0].FullUri.ToString());
            var library = await _plexApi.GetLibrary(servers[0].AccessToken, servers[0].FullUri.ToString(), libraries.MediaContainer.Directory[0].Key);
            var media = await _plexApi.GetMetadata(servers[0].AccessToken, servers[0].FullUri.ToString(), library.MediaContainer.Metadata[0].Key.TrimStart('/'));
            return Ok(media);
        }

    }
}