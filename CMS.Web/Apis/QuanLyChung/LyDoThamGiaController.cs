using CMS.Core.Interfaces.Services;
using CMS.Infrastructure;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CMS.Web.Apis
{
    public class LyDoThamGiaController : BaseApiController
    {
        private readonly ILyDoThamGiaService _lyDoThamGiaService;

        public LyDoThamGiaController(ILyDoThamGiaService lyDoThamGiaService)
        {
            _lyDoThamGiaService = lyDoThamGiaService;
        }

        [ProducesResponseType(typeof(PagedResult<BaiTapDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet]
        public async Task<IActionResult> GetLyDoThamGias([FromQuery] string keywords = null,
                            [FromQuery] Pagination pagination = null)
        {
            var query = _lyDoThamGiaService.GetLyDoThamGia(keywords);
            var lyDo = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = lyDo.TotalCount;
            var result = new PagedResult<LyDoThamGiaDTO>(pagination, lyDo.Select(LyDoThamGiaDTO.FromEntity));
            return Ok(result);
        }
    }
}