using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class HocVienController : BaseApiController
    {
        private readonly IHocVienService _hocVienService;
        private readonly IUserService _userService;
        private readonly IKhoaHocService _khoaHocService;
        private readonly UserManager<ApplicationUser> _userManager;

        public HocVienController(
            UserManager<ApplicationUser> userManager,
            IHocVienService hocVienService,
            IUserService userService,
            IKhoaHocService khoaHocService)
        {
            _userManager = userManager;
            _hocVienService = hocVienService;
            _userService = userService;
            _khoaHocService = khoaHocService;
        }

        [ProducesResponseType(typeof(PagedResult<HocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetHocVien([FromQuery] string keywords = null,
            [FromQuery] int? trungTamId = null,
            [FromQuery] int? khoaHocId = null,
            [FromQuery] int? lopHocId = null,
            [FromQuery] int? trangThaiId = null,
            [FromQuery] bool? goiHocChinhThuc = null,
            [FromQuery] bool? hinhThucHocOnline = null,
            [FromQuery] int? goiHoc = null,
            [FromQuery] int? dotTuyenSinhId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _hocVienService.GetHocVien(keywords, trungTamId, khoaHocId, lopHocId, trangThaiId, goiHocChinhThuc, hinhThucHocOnline, goiHoc, dotTuyenSinhId);
            var hocVien = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = hocVien.TotalCount;
            var hocVienDTO = hocVien.Select(HocVienDTO.FromEntity);
            var tmpLstHocVien = hocVienDTO.ToList();
            for (int i = 0; i < tmpLstHocVien.Count; i++)
            {
                tmpLstHocVien[i].ThongTinHocTap = await _hocVienService.GetThongTinHocTap(tmpLstHocVien[i].Id);
            }
            hocVienDTO = tmpLstHocVien.AsEnumerable();
            var result = new PagedResult<HocVienDTO>(pagination, hocVienDTO);
            return Ok(result);
        }

        [ProducesResponseType(typeof(HocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetHocVienById(int id)
        {
            var hocVien = await _hocVienService.GetHocVienById(id);
            var result = HocVienDTO.FromEntity(hocVien);
            return Ok(result);
        }

        [ProducesResponseType(typeof(HocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("thongtincanhan"), Authorize]
        public async Task<IActionResult> GetHocVienByUsername()
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                var res = await _hocVienService.GetHocVienById(hocVien.Id);
                var result = HocVienDTO.FromEntity(res);
                return Ok(result);
            }
            return Unauthorized();
        }

        [ProducesResponseType(typeof(HocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("thongtinhoctap"), Authorize]
        public async Task<IActionResult> GetThongTinHocTap()
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                var result = await _hocVienService.GetThongTinHocTap(hocVien.Id);
                return Ok(result);
            }
            return null;
        }

        [ProducesResponseType(typeof(HocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateHocVien(HocVienDTO hocVienDTO)
        {
            var hocVien = hocVienDTO.ToEntity();
            var seviceResult = await _hocVienService.CreateHocVien(hocVien);
            if (!seviceResult.Succeeded)
                return BadRequest(seviceResult.Errors);
            return Ok(hocVienDTO);
        }

        [ProducesResponseType(typeof(HocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateHocVien(int id, [FromBody] HocVienDTO hocVienDTO)
        {
            var hocVien = hocVienDTO.ToEntity();
            await _hocVienService.UpdateHocVien(hocVien);
            return Ok();
        }

        [ProducesResponseType(typeof(HocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("capnhatthongtincanhan"), Authorize]
        public async Task<IActionResult> UpdateThongTinCaNhanHocVien([FromBody] HocVienDTO hocVienDTO)
        {
            var hocVienLogin = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVienLogin.Id != hocVienDTO.Id)
                return BadRequest();
            var hocVien = hocVienDTO.ToEntity();
            await _hocVienService.UpdateThongTinHocVien(hocVien);
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteHocVien(int id)
        {
            var hocVien = await _hocVienService.GetHocVienById(id);
            if (hocVien == null) return BadRequest("Học viên không tồn tại");
            var applicationUser = _userManager.Users.FirstOrDefault(x => x.UserName == hocVien.Account);
            if (applicationUser != null) await _userManager.DeleteAsync(applicationUser);
            await _hocVienService.DeleteHocVien(id);
            return Ok();
        }

        /// <summary>
        /// KhanhTQ - Lấy danh sách lịch sử điểm danh cá nhân
        /// </summary>
        /// <param name="trangThaiDiemDanh">trạng thái điểm danh: mặc định null - tất cả; 1 - Đến đúng giờ; 2 - Đến trễ; 3 - Xin nghỉ</param>
        /// <param name="tuNgay">Thời gian điểm danh từ ngày: Mặc định null</param>
        /// <param name="denNgay">Thời gian điểm danh đến ngày: Mặc định null</param>
        /// <param name="pagination">Phân trang dữ liệu</param>
        /// <returns>Danh sách điểm danh của tài khoản đang đăng nhập</returns>
        [ProducesResponseType(typeof(PagedResult<DiemDanhHocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("lichsudiemdanh")]
        [Authorize]
        public async Task<IActionResult> GetLichSuDiemDanhCaNhanAsync([FromQuery] int? trangThaiDiemDanh = null,
            [FromQuery] DateTime? tuNgay = null,
            [FromQuery] DateTime? denNgay = null,
            [FromQuery] Pagination pagination = null)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            var query = _hocVienService.GetLichSuDiemDanh(hocVien.Id, trangThaiDiemDanh, tuNgay, denNgay);
            var danhSachDiemDanh = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachDiemDanh.TotalCount;
            var result = new PagedResult<DiemDanhHocVienDTO>(pagination, danhSachDiemDanh.Select(DiemDanhHocVienDTO.FromEntity));
            return Ok(result);
        }

        /// <summary>
        /// KhanhTQ - Lấy danh sách điểm danh
        /// </summary>
        /// <param name="trangThaiDiemDanh">trạng thái điểm danh: mặc định null - tất cả; 1 - Đến đúng giờ; 2 - Đến trễ; 3 - Xin nghỉ</param>
        /// <param name="tuNgay">Thời gian điểm danh từ ngày: Mặc định null</param>
        /// <param name="denNgay">Thời gian điểm danh đến ngày: Mặc định null</param>
        /// <param name="pagination">Phân trang dữ liệu</param>
        /// <returns>Danh sách điểm danh của tài khoản đang đăng nhập</returns>
        [ProducesResponseType(typeof(PagedResult<DiemDanhHocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("diemdanhhocvien")]
        [Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetDanhSachDiemDanhAsync(
            [FromQuery] string keywords,
            [FromQuery] DateTime tuNgayDiemDanh,
            [FromQuery] DateTime denNgayDiemDanh,
            [FromQuery] int? trangThaiDiemDanh = null,
            [FromQuery] int? caHoc = null,
            [FromQuery] int? lopHocId = null,
            [FromQuery] int? hinhThucHoc = null,
            [FromQuery] int? trangThaiId = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _hocVienService.GetDanhSachDiemDanh(keywords, tuNgayDiemDanh, denNgayDiemDanh, trangThaiDiemDanh, caHoc, lopHocId, hinhThucHoc, trangThaiId);
            var danhSachHocVienDiemDanh = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachHocVienDiemDanh.TotalCount;
            var result = new PagedResult<HocVienDiemDanhDTO>(pagination, danhSachHocVienDiemDanh.Select(HocVienDiemDanhDTO.FromEntity));
            return Ok(result);
        }

        /// <summary>
        /// KhanhTQ - Điểm danh học viên
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="ngayDiemDanh"></param>
        /// <param name="trangThaiDiemDanh"></param>
        /// <param name="caHoc"></param>
        /// <param name="pagination"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(PagedResult<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("diemdanhhocvien"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> DiemDanhHocVienAsync([FromBody] DiemDanhHocVienDTO diemDanhHocVien)
        {
            var nguoiDiemDanh = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (nguoiDiemDanh == null) return Unauthorized();
            var result = await _hocVienService.DiemDanhHocVien(diemDanhHocVien.ThoiGianDiemDanh.Value, diemDanhHocVien.LyDoNghi, diemDanhHocVien.GhiChu, diemDanhHocVien.LinkAnhChungNhan, diemDanhHocVien.LichHocId, nguoiDiemDanh.Id, diemDanhHocVien.IsOnline);
            return Ok(result);
        }

        /// <summary>
        /// KhanhTQ - Lấy danh sách khóa học mà học viên đăng ký
        /// </summary>
        /// <returns>Đối tượng khóa học</returns>
        [ProducesResponseType(typeof(PagedResult<DangKyHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("khoahocdangky"), Authorize]
        public async Task<IActionResult> GetDanhSachKhoaHocDangKy([FromQuery] int? trungTamId = null, [FromQuery] Pagination pagination = null)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                var query = _khoaHocService.GetDanhSachKhoaHocHocVien(hocVien.Id, true, trungTamId);
                var danhSachDangKyHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
                pagination.TotalItems = danhSachDangKyHoc.TotalCount;
                //var dangKyHocDTO = danhSachDangKyHoc.Select(DangKyHocDTO.FromEntity);
                //var temp = dangKyHocDTO.ToList();
                //for (int i = 0; i < temp.Count; i++)
                //{
                //    temp[i].TyLeHoanThanh = _khoaHocService.CalTyLeHoanThanh(temp[i].ToEntity());
                //}
                //dangKyHocDTO = temp;
                var result = new PagedResult<DangKyHocDTO>(pagination, danhSachDangKyHoc.Select(DangKyHocDTO.FromEntity));
                return Ok(result);
            }
            return Unauthorized();
        }
        /// <summary>
        /// KhanhTQ - Lấy danh sách khóa học mà học viên chưa đăng ký
        /// </summary>
        /// <returns>Đối tượng khóa học</returns>
        [ProducesResponseType(typeof(PagedResult<DangKyHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("khoahocchuadangky"), Authorize]
        public async Task<IActionResult> GetDanhSachKhoaHocChuaDangKy([FromQuery] int? trungTamId = null, [FromQuery] Pagination pagination = null)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien != null)
            {
                var query = _khoaHocService.GetDanhSachKhoaHocHocVienChuaDangKy(hocVien.Id, trungTamId);
                var danhSachDangKyHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
                pagination.TotalItems = danhSachDangKyHoc.TotalCount;
                var result = new PagedResult<DangKyHocDTO>(pagination, danhSachDangKyHoc.Select(DangKyHocDTO.FromEntity));
                return Ok(result);
            }
            return Unauthorized();
        }

        /// <summary>
        /// KhanhTQ - Lấy danh sách khóa học mà học viên đăng ký
        /// </summary>
        /// <returns>Đối tượng khóa học</returns>
        [ProducesResponseType(typeof(PagedResult<DangKyHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{hocVienId}/khoahocdangky"), Authorize]
        public async Task<IActionResult> GetDanhSachKhoaHocHocVien(int hocVienId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _khoaHocService.GetDanhSachKhoaHocHocVien(hocVienId);
            var danhSachDangKyHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachDangKyHoc.TotalCount;
            var result = new PagedResult<DangKyHocDTO>(pagination, danhSachDangKyHoc.Select(DangKyHocDTO.FromEntity));
            return Ok(result);
        }

        /// <summary>
        /// KhanhTQ - Lấy danh sách trạng thái học viên
        /// </summary>
        /// <returns>Danh sách trạng thái học viên</returns>
        [ProducesResponseType(typeof(PagedResult<TrangThaiHocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{hocVienId}/trangthaihocvien"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDanhSachTrangThaiHocVien(int hocVienId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _hocVienService.GetDanhSachTrangThaiHocVien(hocVienId);
            var danhSachTrangThaiHocVien = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachTrangThaiHocVien.TotalCount;
            var result = new PagedResult<TrangThaiHocVienDTO>(pagination, danhSachTrangThaiHocVien.Select(TrangThaiHocVienDTO.FromEntity));
            return Ok(result);
        }

        /// <summary>
        /// KhanhTQ - Giám sát - Lấy danh sách khóa học mà học viên đăng ký
        /// </summary>
        /// <returns>Đối tượng khóa học</returns>
        [ProducesResponseType(typeof(PagedResult<DangKyHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{hocVienId}/giamsat/khoahocdangky"), Authorize(Roles = Roles.TRO_GIANG)]
        public async Task<IActionResult> GetGiamSatDanhSachKhoaHocHocVien(int hocVienId,
            [FromQuery] Pagination pagination = null)
        {
            var query = _khoaHocService.GetDanhSachKhoaHocHocVien(hocVienId, true);
            var danhSachDangKyHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = danhSachDangKyHoc.TotalCount;
            var result = new PagedResult<DangKyHocDTO>(pagination, danhSachDangKyHoc.Select(DangKyHocDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(PagedResult<HocLieuChiTietMonDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("hoclieumon/{chiTietMonHocId}"), Authorize]
        public async Task<IActionResult> GetHocLieuChiTietMon(
                                        int chiTietMonHocId,
                                        [FromQuery] int dangKyHocId,
                                        [FromQuery] string keywords = null,
                                        [FromQuery] Pagination pagination = null)
        {
            HocVien hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var query = _khoaHocService.GetHocLieuMon(chiTietMonHocId, dangKyHocId, hocVien.Id, keywords);
            if (query == null)
                return BadRequest(new List<string>() { "Hãy trở thành học viên chính thức để có thể tải tài liệu!" });
            var hocLieuChiTietMon = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = hocLieuChiTietMon.TotalCount;
            var result = new PagedResult<HocLieuChiTietMonDTO>(pagination, hocLieuChiTietMon.Select(HocLieuChiTietMonDTO.FromEntity));
            return Ok(result);
        }

        [ProducesResponseType(typeof(HocVienDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("dangkytuyensinh")]
        public async Task<IActionResult> TuyenSinhHocVien(HocVienDTO hocVienDTO)
        {
            var hocVien = hocVienDTO.ToEntity();
            var seviceResult = await _hocVienService.DangKyTuyenSinh(hocVien);
            if (!seviceResult.Succeeded)
                return BadRequest(seviceResult.Errors);

            var user = new UserDTO()
            {
                AccessFailedCount = 0,
                UserName = hocVien.Email,
                Password = "123456",
                PhoneNumber = hocVien.Sdt,
                Email = hocVien.Email,
                Roles = new List<string> { Roles.HOC_VIEN }
            };

            var applicationUser = user.ToEntity();
            applicationUser.Id = Guid.NewGuid().ToString();
            var result = await _userManager.CreateAsync(applicationUser, user.Password);
            if (result.Succeeded)
                await _userManager.AddToRolesAsync(applicationUser, user.Roles);
            return Ok(hocVienDTO);

        }

        [ProducesResponseType(typeof(TienDoHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{hocVienId}/khoahoc/{dangKyHocId}/monhoc/{monHocId}/passmonhoc"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> PassMonTrucTiep(int hocVienId, int dangKyHocId, int monHocId)
        {
            await _hocVienService.PassMonTrucTiep(hocVienId, dangKyHocId, monHocId);
            return Ok();
        }
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("khoahoc/{dangKyHocId}/tiendohientai"), Authorize]
        public async Task<IActionResult> GetMonHocHienTai(int dangKyHocId)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var res = await _hocVienService.GetMonHocHienTai(hocVien.Id, dangKyHocId);
            return Ok(new { TienDoHienTai = res });
        }
    }
}