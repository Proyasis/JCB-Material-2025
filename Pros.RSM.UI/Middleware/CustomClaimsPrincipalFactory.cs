using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Pros.RSM.Business.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Pros.RSM.UI.Middleware
{
    public class CustomClaimsPrincipalFactory :
    UserClaimsPrincipalFactory<ApplicationUser,
    Microsoft.AspNetCore.Identity.IdentityRole>
    {
        public CustomClaimsPrincipalFactory(
           UserManager<ApplicationUser> userManager,
           RoleManager<IdentityRole> roleManager,
           IOptions<IdentityOptions> optionsAccessor) :
              base(userManager, roleManager, optionsAccessor)
        {
        }

        public async override Task<ClaimsPrincipal>
           CreateAsync(ApplicationUser user)
        {
            var principal = await base.CreateAsync(user);

            // Add your claims here
            //   ((ClaimsIdentity)principal.Identity).
            //      AddClaims(new[] {
            //new Claim(ClaimTypes.DateOfBirth,
            //   user.BirthDate.ToString())
            //   });

            return principal;
        }
    }
}
