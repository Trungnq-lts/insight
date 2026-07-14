using CMS.Core.Enums;
using CMS.Core.Interfaces.Services;
using CMS.Core.Interfaces.Services.TestOnline;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis.TestOnline
{
    public class BaiThiController : BaseApiController
    {
        private readonly IBaiThiService _baiThiService;
        private readonly IHocVienService _hocVienService;

        public BaiThiController(IBaiThiService baiThiService, IHocVienService hocVienService)
        {
            _baiThiService = baiThiService;
            _hocVienService = hocVienService;
        }
        [ProducesResponseType(typeof(PagedResult<BaiThiDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("dethi/{deThiId}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetBaiThi(
            int deThiId,
            [FromQuery] string keywords = null,
            [FromQuery] Pagination pagination = null)
        {
            await _baiThiService.ScanBaiThi(deThiId);
            var query = _baiThiService.GetBaiThi(keywords, deThiId);
            var baiThi = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = baiThi.TotalCount;
            var baiThiDTO = baiThi.Select(BaiThiDTO.FromEntity);
            var lstTmp = baiThiDTO.ToList();
            lstTmp.ForEach(x =>
            {
                if (x.ThoiGianHoanThanh.HasValue)
                {
                    x.ThoiGianLamBai = (int)x.ThoiGianHoanThanh.Value.Subtract(x.ThoiGianTao).TotalSeconds;
                }
                else x.ThoiGianLamBai = 0;

                if (!x.TongDiemCham.HasValue) x.TongDiemCham = 0;
            });
            lstTmp = lstTmp.OrderByDescending(x => x.TongDiemCham.Value).ThenBy(x => x.ThoiGianLamBai).ToList();
            int first = 1;
            lstTmp.ForEach(x =>
            {
                if (pagination.ItemsPerPage != -1)
                {
                    x.ThuHang = pagination.ItemsPerPage * (pagination.Page - 1) + first;
                }
                else x.ThuHang = first;
                first++;
            });
            baiThiDTO = lstTmp.AsEnumerable();
            var result = new PagedResult<BaiThiDTO>(pagination, baiThiDTO);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> DeleteBaiThi(int id)
        {
            await _baiThiService.DeleteBaiThi(id);
            return Ok();
        }

    }
}
