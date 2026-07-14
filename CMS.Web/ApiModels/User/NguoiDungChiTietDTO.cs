using Plex.Api.Models;
using System.Collections.Generic;

namespace CMS.Web.ApiModels.User
{
    public class NguoiDungChiTietDTO
    {
        public int Id { get; set; }
        public string TenNguoiDung { get; set; }
        public string IdentityId { get; set; }
        public string Email { get; set; }
        public IEnumerable<UserRole> Roles { get; set; }
    }
}
