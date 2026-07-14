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
    public class MonHocController : BaseApiController
    {
        private readonly IMonHocService _monHocService;
        private readonly IUserService _userService;
        private readonly IDangKyHocService _dangKyHocService;

        public MonHocController(IMonHocService monHocService, IUserService userService, IDangKyHocService dangKyHocService)
        {
            _monHocService = monHocService;
            _userService = userService;
            _dangKyHocService = dangKyHocService;
        }

        [ProducesResponseType(typeof(PagedResult<MonHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetMonHoc(
            [FromQuery] bool isInclude = true,
            [FromQuery] string keywords = null,
            [FromQuery] int? khoaHocId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _monHocService.GetMonHoc(keywords, isInclude, khoaHocId);
            var danhSachMon = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachMon.TotalCount;
            //List<MonHocDTO> result = new List<MonHocDTO>();
            //query.ToList().ForEach(x =>
            //{
            //    MonHocDTO monHoc = MonHocDTO.FromEntity(x);
            //    result.Add(monHoc);
            //});
            //var res = result.Select(x => new MonHocDTO
            //{
            //    Id = x.Id,
            //    TongSoBaiTap = x.ChiTietMonHoc.Where(y => y.TrangThai.Value).Sum(y => y.TongSoBaiTap),
            //    GioiThieu = x.GioiThieu,
            //    TrangThai = x.TrangThai,
            //    TenKhoaHoc = x.TenKhoaHoc,
            //    KyHieu = x.KyHieu,
            //    //CauHoi = x.CauHoiPhongVan.Count(),
            //    TenMon = x.TenMon,
            //    SoNgayHoanThanh = x.SoNgayHoanThanh,
            //    LinkIcon = x.LinkIcon,
            //    TiLeCanDat = x.TiLeCanDat
            //});
            //var data = danhSachMon.Select(MonHocDTO.FromEntity);
            var res = new PagedResult<MonHocDTO>(pagination, danhSachMon.Select(MonHocDTO.FromEntity));
            return Ok(res);
        }
        [ProducesResponseType(typeof(MonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetMonHocById(int id)
        {
            var monHoc = await _monHocService.GetMonHocById(id);
            var result = MonHocDTO.FromEntity(monHoc);
            // MonHocDTO dulieu = new MonHocDTO();
            var data = new MonHocDTO
            {
                Id = result.Id,
                // TongSoBaiTap = result.ChiTietMonHoc.Sum(y => y.TongSoBaiTap),
                GioiThieu = result.GioiThieu,
                LinkIcon = result.LinkIcon,
                TrangThai = result.TrangThai,
                TenKhoaHoc = result.TenKhoaHoc,
                KyHieu = result.KyHieu,
                TiLeCanDat = result.TiLeCanDat,
                // CauHoi = result.CauHoiPhongVan.Count(),
                SoNgayHoanThanh = result.SoNgayHoanThanh,
                TenMon = result.TenMon
            };
            return Ok(data);
        }

        [ProducesResponseType(typeof(MonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateMonHoc(MonHocDTO monHocDTO)
        {
            var monHoc = monHocDTO.ToEntity();
            await _monHocService.CreateMonHoc(monHoc);
            return Ok(monHoc);
        }

        [ProducesResponseType(typeof(MonHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateMonHoc(int id, [FromBody] MonHocDTO monHocDTO)
        {
            var monHoc = monHocDTO.ToEntity();
            await _monHocService.UpdateMonHoc(monHoc);

            return Ok(monHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteMonHoc(int id)
        {
            await _monHocService.DeleteMonHoc(id);
            return Ok();
        }

        /// <summary>
        /// TrangNTH - lấy danh sách các môn học trong khóa học mà học viên đăng ký
        /// </summary>
        /// <param name="khoaHocId"></param>
        /// <returns>Danh sách các môn học kèm theo tiến trình học của học viên</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{dangKyHocId}"), Authorize]
        public async Task<IActionResult> GetMonHocHocVien(int dangKyHocId)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                var lstMonHocHocVien = _monHocService.GetMonHocHocVien(hocVien.Id, dangKyHocId);
                var res = lstMonHocHocVien.Select(x => new
                {
                    x.Id,
                    x.TenMon,
                    x.KyHieu,
                    x.TiLeCanDat,
                    x.LinkIcon,
                    x.GioiThieu,
                    x.SoNgayHoanThanh,
                    x.TienDoHoc,
                    DangKyHocId = dangKyHocId
                });
                return Ok(res);
            }
            return BadRequest();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hocvien/{dangKyHocId}/monhoc/{monHocId}"), Authorize]
        public async Task<IActionResult> GetChiTietMonHocHocVien(int dangKyHocId, int monHocId)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                var monHoc = await _monHocService.GetMonHocHocVien(hocVien.Id, dangKyHocId, monHocId);
                return Ok(MonHocDTO.FromEntity(monHoc));
            }
            return BadRequest();
        }

        /// <summary>
        /// TrangNTH - lấy danh sách các môn học trong khóa học mà học viên đăng ký
        /// </summary>
        /// <param name="hocVienId"></param>
        /// <param name="khoaHocId"></param>
        /// <returns></returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("giamsat/{dangKyHocId}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetGiamSatMonHoc(int dangKyHocId)
        {
            DangKyHoc dangKyHoc = await _dangKyHocService.GetDangKyHocById(dangKyHocId);

            var lstMonHocHocVien = _monHocService.GetMonHocHocVien(dangKyHoc.HocVienId, dangKyHoc.Id);
            var result = lstMonHocHocVien.Select(MonHocDTO.FromEntity);
            return Ok(result);
        }
    }
}