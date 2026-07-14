using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CMS.Web.Controllers
{
    [Route("mini-game")]
    public class MiniGameController : Controller
    {
        private readonly ILogger<MiniGameController> _logger;

        public MiniGameController(ILogger<MiniGameController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return PartialView();
        }
    }
}
