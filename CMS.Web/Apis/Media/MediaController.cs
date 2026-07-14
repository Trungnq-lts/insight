using CMS.Core.Entities.Media;
using CMS.Core.Services.Media;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class MediaController : BaseApiController
    {
        private IWebHostEnvironment hostingEnvironment;
        private readonly IMediaService _mediaService;

        public MediaController(
                IWebHostEnvironment _hostingEnvironment, IMediaService mediaService)
        {
            this.hostingEnvironment = _hostingEnvironment;
            _mediaService = mediaService;
        }

        [Authorize]
        [ProducesResponseType(typeof(PagedResult<MediaFolderDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetFolders(
            [FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _mediaService.GetMediaFolders(keywords);
            var folders = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = folders.TotalCount;
            var result = new PagedResult<MediaFolderDTO>(pagination, folders.Select(MediaFolderDTO.FromEntity));
            return Ok();
        }
        [Authorize]
        [ProducesResponseType(typeof(PagedResult<MediaFolderDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("myFolders"), Authorize]
        public async Task<IActionResult> GetMyFolders([FromQuery] string keywords = null, [FromQuery] int? parentId = null,
            [FromQuery] Pagination pagination = null)
        {
            var account = User.Identity.Name;
            var query = _mediaService.GetMediaFolders(keywords, parentId, account);
            var folders = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = folders.TotalCount;
            var result = new PagedResult<MediaFolderDTO>(pagination, folders.Select(MediaFolderDTO.FromEntity));
            return Ok(result);
        }
        [Authorize]
        [ProducesResponseType(typeof(PagedResult<MediaFileDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("myFolder/{folderId}"), Authorize]
        public async Task<IActionResult> GetMyFoderDetail(int folderId)
        {
            var account = User.Identity.Name;
            var folder = await _mediaService.GetMediaFolderById(folderId, account);
            var result = MediaFolderDTO.FromEntity(folder);
            return Ok(result);
        }

        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("myFolder/{folderId}"), Authorize]
        public async Task<IActionResult> DeleteMyFoder(int folderId)
        {
            var account = User.Identity.Name;
            await _mediaService.DeleteFolder(folderId);
            return Ok();
        }

        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("myFile/{fileId}"), Authorize]
        public async Task<IActionResult> DeleteMyFile(int fileId)
        {
            var account = User.Identity.Name;
            await _mediaService.DeleteFile(fileId, false);
            return Ok();
        }

        [Authorize]
        [ProducesResponseType(typeof(MediaFolderDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("myFolder"), Authorize]
        public async Task<IActionResult> CreateMyFoder([FromBody] MediaFolderDTO folder)
        {
            var account = User.Identity.Name;
            var result = await _mediaService.CreateFolder(folder.ToEntity(), account);
            return Ok(result);
        }
        [Authorize]
        [DisableRequestSizeLimit]
        [ProducesResponseType(typeof(MediaFileDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("myFolder/{folderId}/upload"), Authorize]
        public async Task<IActionResult> UploadMyFile(int folderId)
        {
            string folderName = "MediaFiles";
            string webRootPath = hostingEnvironment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            if (!Directory.Exists(newPath))
            {
                Directory.CreateDirectory(newPath);
            }
            try
            {
                var results = new List<MediaFile>();
                foreach (var file in Request.Form.Files)
                {
                    using (var stream = file.OpenReadStream())
                    {
                        var mediaFile = await _mediaService.SaveFileAsync(folderId, file.FileName, newPath, stream, User.Identity.Name, false);
                        results.Add(mediaFile);
                    }
                }
                return Ok(results.Select(MediaFileDTO.FromEntity));
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi upload file");
            }
        }

        [DisableRequestSizeLimit]
        [ProducesResponseType(typeof(MediaFileDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("baitap/{chiTietTepLamId}/upload/{isTransient}"), Authorize]
        public async Task<IActionResult> UploadFileBaiTap(int chiTietTepLamId, bool isTransient)
        {
            string folderName = "MediaFiles";
            string webRootPath = hostingEnvironment.WebRootPath;
            string newPath = Path.Combine(webRootPath, folderName);
            if (!Directory.Exists(newPath))
            {
                Directory.CreateDirectory(newPath);
            }
            try
            {
                foreach (var file in Request.Form.Files)
                {
                    using (var stream = file.OpenReadStream())
                    {
                        await _mediaService.SaveFileBaiTapAsync(chiTietTepLamId, file.FileName, newPath, stream, User.Identity.Name, isTransient);
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi upload file");
            }
        }


        [HttpGet]
        [Route("download/{fileId}/{fileName}")]
        public async Task<IActionResult> DownloadAsync(int fileId, string fileName)
        {
            var file = _mediaService.GetFileById(fileId);
            if (file == null || !System.IO.File.Exists(file.Path))
                return BadRequest("File not found!");

            var memory = new MemoryStream();
            using (var stream = new FileStream(file.Path, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }

            memory.Position = 0;
            return File(memory, file.MimeType, file.Name);
        }

    }
}