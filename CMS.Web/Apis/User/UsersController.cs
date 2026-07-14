using CMS.Core.Entities;
using CMS.Core.Enums;
using CMS.Core.Extensions;
using CMS.Core.Interfaces;
using CMS.Core.Interfaces.Services;
using CMS.Core.Services.Email;
using CMS.Infrastructure;
using CMS.Infrastructure.Data;
using CMS.Web.ApiModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMS.Web.Areas.Identity.Pages.Account.LoginModel;
namespace CMS.Web.Apis
{
    public class UsersController : BaseApiController
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;
        private readonly IHocVienService _hocVienService;
        private readonly IRepository<HocVien> _hocVienRepository;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<UsersController> _logger;
        private readonly IEmailSender _emailSender;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IUserService userService,
            IHocVienService hocVienService,
            ILogger<UsersController> logger,
            IEmailSender emailSender,
            IRepository<HocVien> hocVienRepository)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userService = userService;
            _hocVienService = hocVienService;
            _logger = logger;
            _emailSender = emailSender;
            _hocVienRepository = hocVienRepository;
        }

        [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("myaccount/roles"), Authorize]
        public async Task<IActionResult> GetMyRoles()
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == User.Identity.Name);
            if (user == null)
                return BadRequest();
            var roles = await _userManager.GetRolesAsync(user);
            return Ok(roles);
        }

        [ProducesResponseType(typeof(PagedResult<UserDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet(""), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetUsers([FromQuery] string keywords = null, [FromQuery] List<string> roles = null,
            [FromQuery] Pagination pagination = null)
        {
            var query = _userManager.Users
                .Include(x => x.UserRoles)
                .ThenInclude(x => x.Role)
                .AsNoTracking();
            if (keywords.HasValue())
                query = query.Where(x => x.UserName.Contains(keywords));
            if (!roles.IsNullOrEmpty())
                query = query.Where(x => x.UserRoles.Any(x => roles.Contains(x.Role.Name)));
            var users = PagedList.Create(query, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = users.TotalCount;
            var results = new PagedResult<UserDTO>(pagination, users.Select(UserDTO.FromEntity));
            return Ok(results);
        }
        [ProducesResponseType(typeof(PagedResult<UserDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("laydanhsachtrogiang"), Authorize(Roles = Roles.ADMIN_TRO_GIANG)]
        public async Task<IActionResult> GetMentor([FromQuery] string keywords = null,
                                                   [FromQuery] Pagination pagination = null)
        {
            //var query = _userManager.Users
            //    .Include(x => x.UserRoles)
            //    .ThenInclude(x => x.Role)
            //    .AsNoTracking();
            //if (keywords.HasValue())
            //    query = query.Where(x => x.UserName.Contains(keywords));
            //if (!roles.IsNullOrEmpty())
            //    query = query.Where(x => x.UserRoles.Any(x => roles.Contains(x.Role.Name)));
            var query2 = _hocVienRepository.TableUntracked.Join(_userManager.Users, x => x.Account,
                y => y.Email, (x, y) => new HocVienDTO
                {
                    Id = x.Id,
                    HoTen = x.HoTen,
                    Account = y.Email,
                    Roles = y.UserRoles
                }).Where(x => x.Roles.Any(y => y.Role.Name == Roles.TRO_GIANG));
            var troGiangs = PagedList.Create(query2, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = troGiangs.TotalCount;
            var results = new PagedResult<HocVienDTO>(pagination, troGiangs.Select((x) => x));
            return Ok(query2);
        }
        [ProducesResponseType(typeof(PagedResult<HocVienDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("tutors"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> GetTutors([FromQuery] string keywords = null,
                                                   [FromQuery] Pagination pagination = null)
        {
            var queryUsers = await _userManager.Users
               .AsNoTracking()
               .Include(x => x.UserRoles)
               .ThenInclude(x => x.Role)
               .Where(x => x.UserRoles.Any(x => x.Role.Name == Roles.TRO_GIANG))
               .Select(x => x.UserName)
               .ToListAsync();
            var queryHocVien = _hocVienService.GetHocVien()
                .Where(x => queryUsers.Contains(x.Account));

            if (keywords.HasValue())
                queryHocVien = queryHocVien.Where(x => x.HoTen.ToLower().Contains(keywords.ToLower()));

            var hocViens = PagedList.Create(queryHocVien, pagination.Page - 1, pagination.ItemsPerPage);
            pagination.TotalItems = hocViens.TotalCount;
            var results = new PagedResult<HocVienDTO>(pagination, hocViens.Select(x => new HocVienDTO
            {
                Id = x.Id,
                HoTen = x.HoTen,
                Account = x.Account,
                LinkAnhCaNhan = x.LinkAnhCaNhan,
                Email = x.Email,
                NgaySinh = x.NgaySinh,
                Sdt = x.Sdt,
                DiaChi = x.DiaChi
            }));
            return Ok(results);
        }


        [ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost(""), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> CreateUser(UserDTO user)
        {
            if (await _userManager.Users.AnyAsync(x => x.UserName == user.UserName))
                return BadRequest("Tài khoản đã được sử dụng");
            var applicationUser = user.ToEntity();
            applicationUser.Id = Guid.NewGuid().ToString();
            var result = await _userManager.CreateAsync(applicationUser, user.Password);
            if (result.Succeeded)
                await _userManager.AddToRolesAsync(applicationUser, user.Roles);
            return Ok();
        }

        [ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut(""), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> UpdateUser(UserDTO user)
        {
            var applicationUser = _userManager.Users.FirstOrDefault(x => x.UserName == user.UserName);
            if (applicationUser == null)
                return BadRequest("Tài khoản không tồn tại");
            if (_userManager.Users.Any(x => x.Email == user.Email && x.UserName != user.UserName))
                return BadRequest("Email đã được sử dụng");
            applicationUser.PhoneNumber = user.PhoneNumber;
            applicationUser.Email = user.Email;
            if (user.Password.HasValue())
            {
                var newPassword = _userManager.PasswordHasher.HashPassword(applicationUser, user.Password);
                applicationUser.PasswordHash = newPassword;
            }
            //Update state lock in HocVien
            if (user.LockoutEnd == null || user.LockoutEnd < applicationUser.LockoutEnd)
                await _userService.UpdateStateLock(user.UserName);
            else await _userService.UpdateStateLock(user.UserName, true);

            applicationUser.LockoutEnd = user.LockoutEnd;
            await _userManager.UpdateAsync(applicationUser);
            var userRoles = await _userManager.GetRolesAsync(applicationUser);
            await _userManager.RemoveFromRolesAsync(applicationUser, userRoles);
            await _userManager.AddToRolesAsync(applicationUser, user.Roles);

            return Ok();
        }

        [ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("lock/{username}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> LockAccount(string username)
        {
            var applicationUser = _userManager.Users.FirstOrDefault(x => x.UserName == username);
            if (applicationUser == null)
                return BadRequest("Tài khoản không tồn tại");
            applicationUser.LockoutEnd = DateTimeOffset.Now.AddYears(100);
            await _userManager.UpdateAsync(applicationUser);
            await _userService.UpdateStateLock(username, true);
            return Ok();
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("resetpassword"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> ResetPassword(UserDTO user)
        {
            var applicationUser = _userManager.Users.FirstOrDefault(x => x.UserName == user.UserName);
            if (applicationUser == null)
                return BadRequest("Tài khoản không tồn tại");
            var code = await _userManager.GeneratePasswordResetTokenAsync(applicationUser);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Account/ResetPassword",
                pageHandler: null,
                values: new { area = "Identity", code },
                protocol: Request.Scheme);

            //await _emailSender.SendEmailAsync(
            //    applicationUser.Email,
            //    "Reset Password",
            //    $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
            return Ok();
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpDelete("{userName}"), Authorize(Roles = Roles.ADMIN)]
        public async Task<IActionResult> DeleteUser(string userName)
        {
            var applicationUser = _userManager.Users.FirstOrDefault(x => x.UserName == userName);
            if (applicationUser == null)
                return BadRequest("Tài khoản không tồn tại");
            var hocVien = await _userService.GetHocVienByUsername(userName);
            if (hocVien != null)
                return BadRequest("Tài khoản đang được sử dụng");
            await _userManager.DeleteAsync(applicationUser);
            return Ok();
        }

        [ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost("login")]
        public async Task<IActionResult> Login(InputModel input)
        {
            var result = await _signInManager.PasswordSignInAsync(input.Email, input.Password, input.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                var hocVien = await _userService.GetHocVienByUsername(input.Email);
                if (hocVien != null)
                {
                    hocVien.DangKyHoc = null;
                    return Ok(hocVien);
                }

                else return Unauthorized();
            }
            if (result.IsLockedOut)
            {
                return BadRequest(new List<string> { "Tài khoản đã bị khóa" });
            }
            else
            {
                return Unauthorized();
            }
        }
    }
}