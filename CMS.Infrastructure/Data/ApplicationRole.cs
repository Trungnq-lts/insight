using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace CMS.Infrastructure.Data
{
    public class ApplicationRole : IdentityRole
    {
        public ICollection<ApplicationUserRole> UserRoles { get; set; }
    }
}
