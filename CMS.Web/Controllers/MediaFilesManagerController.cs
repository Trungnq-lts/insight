using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CMS.Web.Controllers
{
    public class MediaFilesManagerController : Controller
    {
        private readonly ILogger<MediaFilesManagerController> _logger;

        public MediaFilesManagerController(ILogger<MediaFilesManagerController> logger)
        {
            _logger = logger;
        }
        // [Authorize]
        public IActionResult Index()
        {
            return PartialView();
        }
    }
}
