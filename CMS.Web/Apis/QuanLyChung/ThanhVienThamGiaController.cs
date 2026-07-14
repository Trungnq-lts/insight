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
using CMS.Infrastructure;

namespace CMS.Web.Apis.QuanLyChung
{
    public class ThanhVienThamGiaController : BaseApiController
    {
        private readonly IThanhVienThamGiaTournament _thanhVienThamGiaTournament;
        public ThanhVienThamGiaController(IThanhVienThamGiaTournament thanhVienThamGiaTournament)
        {
            _thanhVienThamGiaTournament = thanhVienThamGiaTournament;
        }

        [ProducesResponseType(typeof(PagedResult<DoiThuDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet(), Authorize]
        public async Task<IActionResult> GetThanhVienThamGia([FromQuery] string? keywords = null, [FromQuery] int? tourId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _thanhVienThamGiaTournament.GetPageThanhVienThamGia(keywords, tourId);
            var doiThu = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = doiThu.TotalCount;
            var result = new PagedResult<DoiThuDTO>(pagination, doiThu.Select(DoiThuDTO.FromEntity));
            return Ok(result);
        }


    }
}
