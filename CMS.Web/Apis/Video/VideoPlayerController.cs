using Castle.Core.Internal;
using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Plex.Api;
using Plex.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class VideoPlayerController : BaseApiController
    {
        private readonly IVideoPlayerService _videoPlayerService;
        private readonly IUserService _userService;
        private readonly IPlexClient _plexApi;

        public VideoPlayerController(IVideoPlayerService videoPlayerService, IUserService userService,
            IPlexClient plexApi)
        {
            _videoPlayerService = videoPlayerService;
            _userService = userService;
            _plexApi = plexApi;
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("monhoc/{chiTietMonHocId}/videosession/{videoId}"), Authorize]
        public async Task<IActionResult> CreateVideoSession(int chiTietMonHocId, int videoId)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var result = await _videoPlayerService.CreatePlayVideoSession(hocVien.Id, chiTietMonHocId, videoId);
            if (result == null) return BadRequest();
            var videoBaiGiang = await _videoPlayerService.PlayVideo(result.Guid);
            if (videoBaiGiang == null)
                throw new Exception("Video Session Timeout");
            var danhSachLinkVideoBaiGiang = new List<LinkVideoBaiGiangDTO>();
            switch (videoBaiGiang.DefaultHostId)
            {
                case HostVideo.HIPPO_VIDEO:
                    danhSachLinkVideoBaiGiang = videoBaiGiang
                        .LinkVideoBaiGiang.Where(x => x.HostId == HostVideo.HIPPO_VIDEO)
                        .Select(LinkVideoBaiGiangDTO.FromEntity)
                        .ToList();
                    break;
            }

            return Ok(new { result.Guid, Videos = danhSachLinkVideoBaiGiang });
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("giamsat/hocvien/{hocVienId}/monhoc/{chiTietMonHocId}/videosession/{videoId}"), Authorize]
        public async Task<IActionResult> CreateVideoSessionTroGiang(int hocVienId, int chiTietMonHocId, int videoId)
        {
            var troGiang = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (troGiang == null) return Unauthorized();
            var result = await _videoPlayerService.CreatePlayVideoSession(hocVienId, chiTietMonHocId, videoId, troGiang.Id);
            var videoBaiGiang = await _videoPlayerService.PlayVideo(result.Guid);
            if (videoBaiGiang == null)
                throw new Exception("Video Session Timeout");
            var danhSachLinkVideoBaiGiang = new List<LinkVideoBaiGiangDTO>();
            switch (videoBaiGiang.DefaultHostId)
            {
                case HostVideo.HIPPO_VIDEO:
                    danhSachLinkVideoBaiGiang = videoBaiGiang
                        .LinkVideoBaiGiang.Where(x => x.HostId == HostVideo.HIPPO_VIDEO)
                        .Select(LinkVideoBaiGiangDTO.FromEntity)
                        .ToList();
                    break;
            }

            return Ok(new { result.Guid, Videos = danhSachLinkVideoBaiGiang });
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("playvideo/{guid}/{key}")]
        public async Task<IActionResult> PlayVideoSession(Guid guid, string key)
        {
            var hash = getHash();
            if (hash != key)
                return Unauthorized();
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            var videoBaiGiang = await _videoPlayerService.PlayVideo(guid);
            if (videoBaiGiang == null)
                throw new Exception("Video Session Timeout");
            var danhSachLinkVideoBaiGiang = new List<LinkVideoBaiGiangDTO>();
            switch (videoBaiGiang.DefaultHostId)
            {
                case HostVideo.PLEX:
                    danhSachLinkVideoBaiGiang = await getPlexVideos(videoBaiGiang.LinkVideoBaiGiang.Where(x => x.HostId == HostVideo.PLEX));
                    break;
                case HostVideo.GOOGLE_DRIVE:
                    danhSachLinkVideoBaiGiang = videoBaiGiang
                        .LinkVideoBaiGiang.Where(x => x.HostId == HostVideo.GOOGLE_DRIVE)
                        .Select(LinkVideoBaiGiangDTO.FromEntity)
                        .ToList();
                    break;
            }

            return Ok(danhSachLinkVideoBaiGiang);
        }
        private async Task<List<LinkVideoBaiGiangDTO>> getPlexVideos(IEnumerable<LinkVideoBaiGiang> linkVideoBaiGiang)
        {
            var plexAccount = await _videoPlayerService.GetPlexAccountDefault();
            if (plexAccount == null)
                throw new Exception("001. Can not connect to media server");
            if (plexAccount.AuthenticationToken.IsNullOrEmpty())
            {
                User user = await _plexApi
                    .SignIn(plexAccount.Username, plexAccount.Password);
                if (user == null)
                    throw new Exception("002. Can not connect to media server");
                plexAccount.AuthenticationToken = user.AuthenticationToken;
                await _videoPlayerService.UpdatePlexAccount(plexAccount);
            }
            if (plexAccount.AccessToken.IsNullOrEmpty())
            {
                var servers = await _plexApi.GetServers(plexAccount.AuthenticationToken);
                if (servers.IsNullOrEmpty())
                    throw new Exception("003. Can not connect to media server");
                var server = servers.FirstOrDefault(x => x.Name == plexAccount.ServerName);
                if (server == null)
                    throw new Exception("004. Can not connect to media server");
                plexAccount.AccessToken = server.AccessToken;
                plexAccount.ServerFullUri = server.FullUri.ToString();
                await _videoPlayerService.UpdatePlexAccount(plexAccount);
            }
            var res = new List<LinkVideoBaiGiangDTO>();
            foreach (var linkVideo in linkVideoBaiGiang)
            {
                var media = await _plexApi.GetMetadata(plexAccount.AccessToken, plexAccount.ServerFullUri, linkVideo.Key);
                res.Add(LinkVideoBaiGiangDTO.FromEntity(linkVideo));
                var video = new
                {
                    plexAccount.AccessToken,
                    plexAccount.ServerFullUri,
                    media.MediaContainer.Metadata[0].Key,
                    media.MediaContainer.Metadata[0].LibrarySectionTitle,
                    media.MediaContainer.Metadata[0].Title,
                    media.MediaContainer.Metadata[0].Duration,
                    media.MediaContainer.Metadata[0].Media,
                };
            }
            return res;
        }
        [ProducesResponseType(typeof(BlackAppDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("blackapps/{key}")]
        public async Task<IActionResult> GetBlackApps(string key)
        {
            var hash = getHash();
            if (hash != key)
                return Unauthorized();
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            var query = _videoPlayerService.GetBlackApps();
            var result = query.Select(BlackAppDTO.FromEntity).ToList();
            return Ok(result);
        }
        [ProducesResponseType(typeof(VideoPlayerVersionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("videoplayerversions/{key}")]
        public async Task<IActionResult> GetVideoPlayerVersions(string key)
        {
            var hash = getHash();
            if (hash != key)
                return Unauthorized();
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            var query = _videoPlayerService.GetVideoPlayerVersions();
            var result = query.Select(VideoPlayerVersionDTO.FromEntity).ToList();
            return Ok(result);
        }
        private string getHash()
        {
            return GetStringSha256Hash(DateTime.Now.ToString("ddMMYYY"));
        }
        internal string GetStringSha256Hash(string text)
        {
            if (String.IsNullOrEmpty(text))
                return String.Empty;

            using (var sha = new System.Security.Cryptography.SHA256Managed())
            {
                byte[] textData = System.Text.Encoding.UTF8.GetBytes(text);
                byte[] hash = sha.ComputeHash(textData);
                return BitConverter.ToString(hash).Replace("-", String.Empty);
            }
        }
    }
}