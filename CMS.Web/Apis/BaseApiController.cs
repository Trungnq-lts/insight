using Microsoft.AspNetCore.Mvc;

namespace CMS.Web.Apis
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        //private readonly IUserService _userService;
        //public BaseApiController(IUserService userService)
        //{
        //    _userService = userService;
        //}
        //protected async Task<HocVien> GetHocVien(IUserService userService)
        //{
        //    return await userService.GetHocVienByUsername(User.Identity.Name);
        //}
    }
}
