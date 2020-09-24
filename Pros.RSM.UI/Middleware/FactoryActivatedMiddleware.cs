using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Pros.RSM.Business.Models.Security;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Pros.RSM.UI.Middleware
{
    public class FactoryActivatedMiddleware : IMiddleware
    {

        public FactoryActivatedMiddleware()
        {

        }


        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            this.BeginInvoke(context);
            await next.Invoke(context);

            this.EndInvoke(context);
        }

        private void BeginInvoke(HttpContext context)
        {
            try
            {
                var AuthToken = context.Request.Headers.Where(x => x.Key.ToLower() == "authentication").Select(x => x.Value).FirstOrDefault();
                ClaimsIdentity claimsIdentity = new ClaimsIdentity();
                if (AuthToken.Count > 0)
                {
                    var authHeader = AuthToken[0];

                    if (authHeader != null)
                    {
                        var token = authHeader.Trim();

                        IdentityModelEventSource.ShowPII = true;

                        SecurityToken validatedToken;
                        TokenValidationParameters validationParameters = new TokenValidationParameters();

                        validationParameters.ValidateLifetime = true;
                        validationParameters.ValidateAudience = false;
                        validationParameters.ValidateIssuer = false;
                        validationParameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(AppSettings.SecurityKey));

                        claimsIdentity = (ClaimsIdentity)(new JwtSecurityTokenHandler().ValidateToken(token, validationParameters, out validatedToken)).Identity;
                        int UserKey = Convert.ToInt32(claimsIdentity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Select(x => x.Value ?? "0").FirstOrDefault());
                        RSMPrincipal user = new RSMPrincipal(UserKey.ToString());
                      

                        user.UserKey = UserKey;
                        user.RoleKey = Convert.ToInt16(claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role).Value.ToString());
                        user.DesignationKey = Convert.ToInt16((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid).Value ?? "0").ToString());

                        user.StaffKey = Convert.ToInt32((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.PrimarySid).Value ?? "0").ToString());
                        user.CompanyKey = Convert.ToInt16((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.GroupSid).Value ?? "0").ToString());
                        user.CompanyName = (claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Spn).Value ?? "").ToString();

                        user.IsGSTIN = Convert.ToBoolean((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Upn).Value ?? "False").ToString());


                        Thread.CurrentPrincipal = user;
                    }
                    else
                    {
                        context.Response.StatusCode = 401;
                        context.Response.Headers.SetCommaSeparatedValues("WWW-Authenticate", "Basic realm=\"dotnetthoughts.net\"");
                    }
                }
                else
                {
                    claimsIdentity = (ClaimsIdentity)context.User.Identity;

                }


                if (claimsIdentity.IsAuthenticated)
                {
                    int UserKey = Convert.ToInt32(claimsIdentity.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Select(x => x.Value ?? "0").FirstOrDefault());

                    if (UserKey != 0)
                    {
                        RSMPrincipal user = new RSMPrincipal(UserKey.ToString());
                        user.UserKey = UserKey;
                        user.RoleKey = Convert.ToInt16(claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role).Value.ToString());
                        user.DesignationKey = Convert.ToInt16((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Sid).Value ?? "0").ToString());
                        user.StaffKey = Convert.ToInt32((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.PrimarySid).Value ?? "0").ToString());
                        user.CompanyKey = Convert.ToInt16((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.GroupSid).Value ?? "0").ToString());
                        user.CompanyName = (claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Spn).Value ?? "").ToString();

                        user.IsGSTIN = Convert.ToBoolean((claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Upn).Value ?? "False").ToString());

                        user.Name = claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name).Value.ToString();
                        Thread.CurrentPrincipal = user;
                    }
                    else
                    {
                        var isAjax = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || context.Request.Headers.Where(x => x.Key.ToLower() == "authentication").Any();
                        if (isAjax)
                        {
                            context.Response.Headers.Add("redirect", "true");
                        }

                    }

                }
               

            }
            catch (Exception ex)
            {
                using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
                {
                    writer.WriteLine(ex.GetBaseException().Message);
                }
            }

        }

        private void EndInvoke(HttpContext context)
        {
            // Do custom work after controller execution
        }
    }
}
