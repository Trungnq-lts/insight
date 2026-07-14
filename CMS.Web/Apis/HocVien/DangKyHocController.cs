using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using CMS.Web.ApiModels.HocVien;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
namespace CMS.Web.Apis
{
    public class DangKyHocController : BaseApiController
    {
        private readonly IDangKyHocService _dangKyHocService;
        private readonly IUserService _userService;

        public DangKyHocController(IDangKyHocService dangKyHocService, IUserService userService)
        {
            _dangKyHocService = dangKyHocService;
            _userService = userService;
        }

        [ProducesResponseType(typeof(PagedResult<DangKyHocDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet, Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetDangKyHoc([FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _dangKyHocService.GetDangKyHoc(keywords);
            var dangKyHoc = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = dangKyHoc.TotalCount;
            var result = new PagedResult<DangKyHocDTO>(pagination, dangKyHoc.Select(DangKyHocDTO.FromEntity));
            return Ok(result);
        }

        /// <summary>
        /// trangNTH - Trợ giảng - lấy sanh sách giám sát học tập
        /// </summary>
        /// <param name="tenHocVien"></param>
        /// <param name="khoaHocId"></param>
        /// <param name="caHoc"></param>
        /// <param name="tinhTrangBaiTap"></param>
        /// <param name="pagination"></param>
        /// <returns></returns>
        [ProducesResponseType(typeof(PagedResult<GiamSatHocTapDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("giamsathoctap"), Authorize(Roles = Roles.TRO_GIANG)]
        public async Task<IActionResult> GetGiamSatHocTap(
            [FromQuery] string tenHocVien = null,
            [FromQuery] int? khoaHocId = null,
            [FromQuery] int? caHoc = null,
            [FromQuery] int? tinhTrangBaiTap = null,
            [FromQuery] int? lopHocId = null,
            [FromQuery] int? baiTapDaLamTu = null,
            [FromQuery] int? baiTapDaLamDen = null,
            [FromQuery] int? sortType = null,
            [FromQuery] int? trangThaiId = null,
            [FromQuery] int? trungTamId = null,
            [FromQuery] int? troGiangId = null,
            [FromQuery] Pagination pagination = null)
        {
            Core.Enums.CaHoc? ca = null;
            if (caHoc == 1) ca = Core.Enums.CaHoc.CA_SANG;
            if (caHoc == 2) ca = Core.Enums.CaHoc.CA_CHIEU;
            if (caHoc == 3) ca = Core.Enums.CaHoc.CA_TOI;

            var query = _dangKyHocService.GetGiamSatHocVien(
                trungTamId,
                tenHocVien,
                khoaHocId,
                ca,
                tinhTrangBaiTap,
                lopHocId,
                baiTapDaLamTu,
                baiTapDaLamDen,
                trangThaiId,
                troGiangId);
            var res = query.Select(x => new GiamSatHocTapDTO
            {
                Id = x.Id,
                KhoaHocId = x.KhoaHocId,
                HocVienId = x.HocVienId,
                TenHocVien = x.HocVien.HoTen,
                LinkAnhCaNhan = x.HocVien.LinkAnhCaNhan,
                Account = x.HocVien.Account,
                TenKhoaHoc = x.KhoaHoc.KyHieu,
                TenLopHoc = x.LopHoc.TenLopHoc,
                SoBaiDung = x.HocVien.LamBaiTap.Count(y => y.TinhTrang == TinhTrangLamBaiTap.DUNG),
                SoBaiSai = x.HocVien.LamBaiTap.Count(y => y.TinhTrang == TinhTrangLamBaiTap.SAI),
                SoBaiDoi = x.HocVien.LamBaiTap.Count(y => y.TinhTrang == TinhTrangLamBaiTap.DOI),
                SoBaiChuaLam = x.HocVien.LamBaiTap.Count(y => y.TinhTrang == TinhTrangLamBaiTap.CHUA_LAM),
                SoBaiDaLam = x.HocVien.LamBaiTap.Count(),
                TrungTam = x.TrungTam.TenTrungTam,
                TroGiang = x.HocVien.PhanCongTroGiangs.FirstOrDefault() != null ? HocVienDTO.FromEntity(x.HocVien.PhanCongTroGiangs.FirstOrDefault().TroGiang) : null,
            });
            if (sortType.HasValue)
            {
                switch (sortType)
                {
                    case 1://Sort theo số bài đã làm theo tt giảm dần
                        res = res.OrderByDescending(x => x.SoBaiDaLam);
                        break;
                    case 2://Sort theo số bài đã làm theo tt tăng dần
                        res = res.OrderBy(x => x.SoBaiDaLam);
                        break;
                    case 3://Sort theo số bài đúng theo tt giảm dần
                        res = res.OrderByDescending(x => x.SoBaiDung);
                        break;
                    case 4://Sort theo số bài đúng theo tt tăng dần
                        res = res.OrderBy(x => x.SoBaiDung);
                        break;
                    case 5://Sort theo số bài đợi theo tt giảm dần
                        res = res.OrderByDescending(x => x.SoBaiDoi);
                        break;
                    case 6://Sort theo số bài đợi theo tt tăng dần
                        res = res.OrderBy(x => x.SoBaiDoi);
                        break;
                }
            }
            var dangKyHoc = PagedList.Create(res, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = dangKyHoc.TotalCount;
            var result = new PagedResult<GiamSatHocTapDTO>(pagination, dangKyHoc);
            return Ok(result);
        }
        /// <summary>
        /// trangNTH - Trợ giảng - lấy sanh sách giám sát học tập
        /// </summary>
        /// <param name="tenHocVien"></param>
        /// <param name="khoaHocId"></param>
        /// <param name="caHoc"></param>
        /// <param name="tinhTrangBaiTap"></param>
        /// <param name="pagination"></param>
        /// <returns></returns>
        //  [ProducesResponseType(typeof(PagedResult<PhanCongHocVienDTO>), StatusCodes.Status200OK)]
        //   [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("phanconghocvien"), Authorize(Roles = Roles.TRO_GIANG)]
        public async Task<IActionResult> GetPhanCongHocVien(
            [FromQuery] int? khoaHocId = null,
            [FromQuery] int? caHoc = null,
            [FromQuery] int? trungTamId = null,
            [FromQuery] Pagination pagination = null)
        {
            Core.Enums.CaHoc? ca = null;
            if (caHoc == 1) ca = Core.Enums.CaHoc.CA_SANG;
            if (caHoc == 2) ca = Core.Enums.CaHoc.CA_CHIEU;
            if (caHoc == 3) ca = Core.Enums.CaHoc.CA_TOI;

            var query = _dangKyHocService.GetPhanCongHocVien(
                trungTamId,
                khoaHocId,
                ca
                );
            var res = query.Select(x => PhanCongHocVienDTO.FromEntity(x));

            var dangKyHoc = PagedList.Create(res, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = dangKyHoc.TotalCount;
            var result = new PagedResult<PhanCongHocVienDTO>(pagination, dangKyHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DangKyHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("{id}"), Authorize]
        public async Task<IActionResult> GetDangKyHocById(int id)
        {
            var dangKyHoc = await _dangKyHocService.GetDangKyHocById(id);
            var result = DangKyHocDTO.FromEntity(dangKyHoc);
            return Ok(result);
        }

        [ProducesResponseType(typeof(DangKyHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost, Authorize]
        public async Task<IActionResult> CreateDangKyHoc(DangKyHocDTO dangKyHocDTO)
        {
            var hocVien = await _userService.GetHocVienByUsername(User.Identity.Name);
            if (hocVien == null) return Unauthorized();
            var dangKyHoc = dangKyHocDTO.ToEntity();
            dangKyHoc.HocVienId = hocVien.Id;
            await _dangKyHocService.CreateDangKyHoc(dangKyHoc);
            dangKyHoc.TienDoHoc = null;
            return Ok(dangKyHoc);
        }

        [ProducesResponseType(typeof(DangKyHocDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateDangKyHoc(int id, [FromBody] DangKyHocDTO dangKyHocDTO)
        {
            var dangKyHoc = dangKyHocDTO.ToEntity();
            await _dangKyHocService.UpdateDangKyHoc(dangKyHoc);
            return Ok(dangKyHoc);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteDangKyHoc(int id)
        {
            await _dangKyHocService.DeleteDangKyHoc(id);
            return Ok();
        }
    }
}