using Castle.Core.Internal;
using CMS.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading.Tasks;

namespace CMS.Web.Controllers
{
    [Route("test-online")]
    public class TestOnlineController : Controller
    {
        private readonly IDeThiService _deThiService;
        public TestOnlineController(IDeThiService deThiService)
        {
            _deThiService = deThiService;
        }
        [Authorize, Route("de-thi")]
        public async Task<IActionResult> DeThi(string metaUrl)
        {
            if (metaUrl.IsNullOrEmpty())
                return BadRequest();
            var url = WebUtility.UrlDecode(metaUrl);
            var deThi = await _deThiService.GetDeThiByMetaUrl(url);
            if (deThi == null)
                return BadRequest();
            return Redirect((Request.IsHttps ? "https://" : "http://") + Request.Host.Value + "/#/test-online/" + deThi.Id);
        }
        [Route("{metaUrl}")]
        public async Task<IActionResult> Index(string metaUrl)
        {
            if (metaUrl.IsNullOrEmpty())
                return BadRequest();
            var url = (Request.IsHttps ? "https://" : "http://") + Request.Host.Value + Request.Path.Value;
            var deThi = await _deThiService.GetDeThiByMetaUrl(url);
            if (deThi == null)
                return BadRequest();
            return View(deThi);
        }
    }
}