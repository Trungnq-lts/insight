using CMS.Core.Enums;
using CMS.Web.ApiModels.QuanLyChung;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CMS.Core.Interfaces.Services.QuanLyChung;
using System.Threading.Tasks;
using CMS.Core.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Web.Apis.QuanLyChung
{
    public class ThiDauController : BaseApiController
    {
        private readonly IThiDauService _service;
        public ThiDauController(IThiDauService service)
        {
            _service = service;
        }

        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("genbaithi"), Authorize]
        public async Task<IActionResult> GenBaiThi()
        {
            var result = await _service.GenBaiThi();
            return Ok(result);
        }

        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("gencodemau"), Authorize]
        public async Task<IActionResult> GenCodeMau(int BaiDauId)
        {
            var result = await _service.GenCodeMau(BaiDauId);
            return Ok(result.Select(c => CodeMauDTO.FromEntity(c)));
        }

        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("genunittest"), Authorize]
        public async Task<IActionResult> GenUnitTest(int BaiDauId)
        {
            var result = await _service.GenUnitTest(BaiDauId);
            return Ok(result.Select(c => TestCaseDTO.FromEntity(c)));
        }

        [ProducesResponseType(typeof(PagedResult<ThuocTinhDanhGiaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("runcode"), Authorize]
        public async Task<IActionResult> RunCode(RunCodeDTO runCodeDTO)
        {
            var result = await _service.Runcode(runCodeDTO);
            return Ok(result);
        }
    }
}
