using Microsoft.AspNetCore.Http;
using Pros.RSM.Business.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Pros.RSM.UI.Middleware
{
    public class RSMMiddleWare
    {
        private readonly RequestDelegate next;
        RSMPrincipal user;
        public RSMMiddleWare(RequestDelegate next, RSMPrincipal objUser)
        {
            this.next = next;
            this.user = objUser;
        }

        public async Task Invoke(HttpContext context)
        {
            this.BeginInvoke(context);
            await this.next.Invoke(context);
            this.EndInvoke(context);
        }

        private void BeginInvoke(HttpContext context)
        {
            var claimsIdentity = (ClaimsIdentity)context.User.Identity;
            user.UserKey = Convert.ToInt32(claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value);
            user.Name = claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name).Value.ToString();
        }

        private void EndInvoke(HttpContext context)
        {
            // Do custom work after controller execution
        }
    }

}
