using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CMS.Web.Controllers
{
    public class TuyenSinhController : Controller
    {
        private readonly ILogger<TuyenSinhController> _logger;

        public TuyenSinhController(ILogger<TuyenSinhController> logger)
        {
            _logger = logger;
        }
        [HttpGet("tuyen-sinh")]
        public IActionResult Index()
        {
            return PartialView();
        }
    }
}
