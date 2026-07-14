using CMS.Core.DTOs;
using CMS.Core.Entities;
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
    public class DanhGiaHocVienController : BaseApiController
    {
        private readonly IDanhGiaHocVienService _DanhGiaHocVienService;

        public DanhGiaHocVienController(IDanhGiaHocVienService DanhGiaHocVienService)
        {
            _DanhGiaHocVienService = DanhGiaHocVienService;
        }

        [ProducesResponseType(typeof(PagedResult<DanhGiaHocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDanhGiaHocVien([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _DanhGiaHocVienService.GetDanhGiaHocVien(keywords);
            var DanhGiaHocVien = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = DanhGiaHocVien.TotalCount;
            var result = new PagedResult<DanhGiaHocVienDTO>(pagination, DanhGiaHocVien.Select(DanhGiaHocVienDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(DanhGiaHocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetDanhGiaHocVienById(int id)
        {
            var DanhGiaHocVien = await _DanhGiaHocVienService.GetDanhGiaHocVienById(id);
            var result = DanhGiaHocVienDTO.FromEntity(DanhGiaHocVien);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DanhGiaHocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateDanhGiaHocVien(DanhGiaHocVienDTO DanhGiaHocVienDTO)
        {
            var DanhGiaHocVien = DanhGiaHocVienDTO.ToEntity();
            await _DanhGiaHocVienService.CreateDanhGiaHocVien(DanhGiaHocVien);
            return Ok(DanhGiaHocVien);
        }

        [ProducesResponseType(typeof(DanhGiaHocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateDanhGiaHocVien(int id, [FromBody] DanhGiaHocVienDTO DanhGiaHocVienDTO)
        {
            var DanhGiaHocVien = DanhGiaHocVienDTO.ToEntity();
            await _DanhGiaHocVienService.UpdateDanhGiaHocVien(DanhGiaHocVien);
            return Ok(DanhGiaHocVien);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteDanhGiaHocVien(int id)
        {
            await _DanhGiaHocVienService.DeleteDanhGiaHocVien(id);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("danhgiahocvienbyhocvienid"), Authorize()]
        public async Task<IActionResult> GetDanhGiaHocVienByHocVienId(int hocVienId)
        {
            var danhGiaHocVien = await _DanhGiaHocVienService.GetDanhGiaHocVienByHocVienId(hocVienId);
            var result = DanhGiaHocVienDTO.FromEntity(danhGiaHocVien);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("gettaptrung"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetTapTrung()
        {
            var query = _DanhGiaHocVienService.GetTapTrung();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getchiukho"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetChiuKho()
        {
            var query = _DanhGiaHocVienService.GetChiuKho();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getdamme"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetDamMe()
        {
            var query = _DanhGiaHocVienService.GetDamMe();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("gettuhoc"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetTuHoc()
        {
            var query = _DanhGiaHocVienService.GetTuHoc();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getgiogiac"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetGioGiac()
        {
            var query = _DanhGiaHocVienService.GetGioGiac();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("gettocdo"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetTocDo()
        {
            var query = _DanhGiaHocVienService.GetTocDo();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getmanguon"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetMaNguon()
        {
            var query = _DanhGiaHocVienService.GetMaNguon();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("gettuduy"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetTuDuy()
        {
            var query = _DanhGiaHocVienService.GetTuDuy();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("gethoptac"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetHopTac()
        {
            var query = _DanhGiaHocVienService.GetHopTac();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getkhanangtuongtac"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetKhaNangTuongTac()
        {
            var query = _DanhGiaHocVienService.GetKhaNangTuongTac();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getsupham"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public IActionResult GetSuPham()
        {
            var query = _DanhGiaHocVienService.GetSuPham();
            return Ok(query);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("danhgiahocvien"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> DanhGiaHocVien(int hocVienId, int tapTrungId, int maNguonId, int chiuKhoId, int tuDuyId, int damMeId, int hopTacId, int tuHocId, int tuongTacId, int gioGiacId, int suPhamId, int tocDoId, string nhanXetTroGiang, string nhanXetEdu, int month, int year)
        {
            await _DanhGiaHocVienService.DanhGiaHocVien(hocVienId, tapTrungId, maNguonId, chiuKhoId, tuDuyId, damMeId, hopTacId, tuHocId, tuongTacId, gioGiacId, suPhamId, tocDoId, nhanXetTroGiang, nhanXetEdu, month, year);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getdanhgiahocvienbyhocvienidformonth"), Authorize()]
        public async Task<IActionResult> GetDanhGiaHocVienByHocVienIdForMonth(int hocVienId)
        {

            return Ok((await _DanhGiaHocVienService.GetDanhGiaHocVienByHocVienIdForMonth(hocVienId)).Select(c => new
            {
                c.Start,
                c.End,
                DanhGiaHocVien = DanhGiaHocVienDTO.FromEntity(c.DanhGiaHocVien)
            }).OrderBy(c => c.Start));
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("getganhgiatieuchuan"), Authorize()]
        public async Task<IActionResult> GetDanhGiaTieuChuan()
        {

            return Ok(await _DanhGiaHocVienService.GetDanhGiaTieuChuan());
        }
    }
}