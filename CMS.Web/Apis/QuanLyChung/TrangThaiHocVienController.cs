using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis
{
    public class TrangThaiHocVienController : BaseApiController
    {
        private readonly ITrangThaiHocVienService _trangThaiHocVienService;
        public TrangThaiHocVienController(ITrangThaiHocVienService trangThaiHocVienService)
        {
            _trangThaiHocVienService = trangThaiHocVienService;
        }
        [ProducesResponseType(typeof(PagedResult<TrangThaiHocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetTrangThaiHocVien([FromQuery] string keywords = null,
           [FromQuery] Pagination pagination = null)
        {
            var query = _trangThaiHocVienService.GetTrangThaiHocVien(keywords);
            var trangThaiHocVien = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = trangThaiHocVien.TotalCount;
            var result = new PagedResult<TrangThaiHocVienDTO>(pagination, trangThaiHocVien.Select(TrangThaiHocVienDTO.FromEntity));
            return Ok(result);
        }
        [ProducesResponseType(typeof(TrangThaiHocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetTrangThaiHocVienById(int id)
        {
            var trangThaiHocVien = await _trangThaiHocVienService.GetTrangThaiHocVienById(id);
            var result = TrangThaiHocVienDTO.FromEntity(trangThaiHocVien);
            return Ok(result);
        }
        //[ProducesResponseType(typeof(TrangThaiHocVienDTO), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[HttpPost, Authorize(Roles = Roles.ADMIN)]
        //public async Task<IActionResult> CreateTrangThaiHocVien(TrangThaiHocVienDTO trangThaiHocVienDTO)
        //{
        //    var trangThaiHocVien = trangThaiHocVienDTO.ToEntity();
        //    await _trangThaiHocVienService.CreateTrangThaiHocVien(trangThaiHocVien);
        //    return Ok(trangThaiHocVien);
        //}

    }
}