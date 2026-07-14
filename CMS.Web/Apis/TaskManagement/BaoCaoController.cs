using CMS.Core.Interfaces.Services.TaskManagement;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using CMS.Web.ApiModels.TaskManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis.TaskManagement
{
    public class BaoCaoController : BaseApiController
    {
        private readonly IUserService _userService;
        private readonly IBaoCaoService _baoCaoService;
        public BaoCaoController(IUserService userService, IBaoCaoService baoCaoService)
        {
            _baoCaoService = baoCaoService;
            _userService = userService;
        }
        [ProducesResponseType(typeof(PagedResult<BaoCaoDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize]
        public async Task<IActionResult> GetBaoCaoByChiTietCongViecId(
           [FromQuery] int chiTietCongViecId,
           [FromQuery] Pagination pagination = null)
        {
            var query = _baoCaoService.GetBaoCaoByChiTietCongViecId(chiTietCongViecId);
            var baoCao = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baoCao.TotalCount;
            var result = new PagedResult<BaoCaoDTO>(pagination, baoCao.Select(BaoCaoDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(BaoCaoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateBaoCao(BaoCaoDTO baoCaoDTO)
        {
            baoCaoDTO.ThoiGianTao = DateTime.Now;
            //Id nguoi tao du an
            //congViecDTO.ThanhVienDuAnId = _userService.GetHocVienByUsername(User.Identity.Name).Id;
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var baoCao = baoCaoDTO.ToEntity();
            await _baoCaoService.CreateBaoCao(baoCao, hocVien.Id);
            return Ok(baoCao);
        }
    }
}
