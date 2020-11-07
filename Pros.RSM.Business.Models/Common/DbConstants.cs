using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Pros.RSM.Business.Models.Security;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
namespace Pros.RSM.Business.Models.ViewModels
{
    public class DbConstants
    {

        public static int AdminUserKey = 1;

        public static string EncryptionKey = "cits$key";
        //private static IHttpContextAccessor httpContextAccessor;
        //public static void SetHttpContextAccessor(IHttpContextAccessor accessor)
        //{
        //    httpContextAccessor = accessor;

        //}

        private static IHttpContextAccessor _httpContextAccessor;



        public static void SetHttpContextAccessor(IHttpContextAccessor accessor)
        {
            _httpContextAccessor = accessor;
            using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            {
                writer.WriteLine("ok");
            }
        }




        public static T GetClaimValue<T>(string ClaimType)
        {
            try
            {

                //try to get authenticated user identity
                var AuthToken = _httpContextAccessor.HttpContext.Request.Headers.Where(x => x.Key.ToLower() == "authentication").Select(x => x.Value).FirstOrDefault();
                ClaimsIdentity claimsIdentity = new ClaimsIdentity();
                string value;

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
                        value = claimsIdentity.Claims.Where(c => c.Type == ClaimType).Select(x => x.Value).FirstOrDefault();


                    }
                    else
                    {
                        return default(T);
                    }
                }
                else
                {
                    var authenticateResult = _httpContextAccessor.HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme).Result;
                    if (!authenticateResult.Succeeded)
                    {

                        return default(T);
                    }
                    value = authenticateResult.Principal.Claims.Where(c => c.Type == ClaimType).Select(x => x.Value).FirstOrDefault();

                }
                var t = typeof(T);
                if (t.IsGenericType && t.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
                {
                    if (value == null)
                    {
                        return default(T);
                    }

                    t = Nullable.GetUnderlyingType(t);
                }
                return (T)Convert.ChangeType(value, t);
            }
            catch (Exception ex)
            {
                using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
                {
                    writer.WriteLine(ex.GetBaseException().Message);
                }
                return default(T);
            }

        }
        public static class User
        {
            //public static int UserKey { get { return Convert.ToInt32(httpContextAccessor.HttpContext != null && httpContextAccessor.HttpContext.User.Identity.IsAuthenticated ? (((ClaimsIdentity)httpContextAccessor.HttpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value ?? "0").ToString() : "0"); } }
            //public static short RoleKey { get { return Convert.ToInt16(httpContextAccessor.HttpContext != null && httpContextAccessor.HttpContext.User.Identity.IsAuthenticated ? (((ClaimsIdentity)httpContextAccessor.HttpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role).Value ?? "0").ToString() : "0"); } }
            //public static short BranchKey { get { return Convert.ToInt16(httpContextAccessor.HttpContext != null && httpContextAccessor.HttpContext.User.Identity.IsAuthenticated ? (((ClaimsIdentity)httpContextAccessor.HttpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == ClaimTypes.GroupSid).Value ?? "0").ToString() : "0"); } }
            ////public static short CompanyKey { get { return Convert.ToInt16(httpContextAccessor.HttpContext != null && httpContextAccessor.HttpContext.User.Identity.IsAuthenticated ? (((ClaimsIdentity)httpContextAccessor.HttpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == ClaimTypes.PrimaryGroupSid).Value ?? "0").ToString() : "0"); } }
            //public static string Name { get { return (httpContextAccessor.HttpContext != null && httpContextAccessor.HttpContext.User.Identity.IsAuthenticated ? ((ClaimsIdentity)httpContextAccessor.HttpContext.User.Identity).Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name).Value.ToString() : ""); } }

            public static int UserKey { get { return DbConstants.GetClaimValue<int>(ClaimTypes.NameIdentifier); } }
            public static int? StaffKey { get { return DbConstants.GetClaimValue<int?>(ClaimTypes.PrimarySid); } }
            public static short RoleKey { get { return DbConstants.GetClaimValue<short>(ClaimTypes.Role); } }
            public static short DesignationKey { get { return DbConstants.GetClaimValue<short>(ClaimTypes.Sid); } }

            public static short BranchKey { get { return (short)(Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity.IsAuthenticated ? (Thread.CurrentPrincipal as RSMPrincipal).BranchKey ?? 0 : 0); } }
            public static short CompanyKey { get { return DbConstants.GetClaimValue<short>(ClaimTypes.GroupSid); } }
            public static string CompanyName { get { return DbConstants.GetClaimValue<string>(ClaimTypes.Spn); } }

            public static string Name { get { return DbConstants.GetClaimValue<string>(ClaimTypes.Name); } }
            public static bool IsGSTIN
            {
                get { return DbConstants.GetClaimValue<bool>(ClaimTypes.Upn); }
            }


            //public static short CountryKey { get { return (short)(Thread.CurrentPrincipal.Identity.IsAuthenticated ? (Thread.CurrentPrincipal as RSMPrincipal).CountryKey ?? 0 : 0); } }
        }
        public static class AppMode
        {
            public const byte Demo = 0;
            public const byte Live = 1;
        }
        public static class StatusKey
        {
            public const byte Active = 1;
            public const byte Deactive = 2;
        }

        public static class UpdationType
        {
            public const byte Cancel = 4;
            public const byte Create = 1;
            public const byte Delete = 3;
            public const byte Update = 2;
        }

        public static class LogType
        {
            public const byte Info = 1;
            public const byte Error = 2;
            public const byte Warn = 3;
            public const byte Debug = 4;
            public const byte Fatal = 5;


        }
        public static class Designation
        {
            public const byte ManagingDirector = 1;
            public const byte OfficeStaff = 2;
            public const byte Driver = 3;
            public const byte Cleaner = 4;
            public const byte Operator = 5;
        }
        public static class TripStatus
        {
            public const byte Pending = 1;
            public const byte Started = 2;
            public const byte Finished = 3;
        }

        public static class TripScheduleStatus
        {
            public const byte Started = 1;
            public const byte Today = 2;
            public const byte Tomorrow = 3;
            public const byte Upcoming = 4;
            public const byte Pending = 5;
            public const byte History = 6;
        }
        public static class RentType
        {
            public const byte Fixed = 1;
            public const byte Day = 2;
            public const byte Hour = 3;
            public const byte Week = 4;
            public const byte Kilometer = 5;
        }
        public static class Gender
        {
            public const byte Male = 1;
            public const byte Female = 2;

        }
        public static class Role
        {
            public const byte Admin = 1;
            public const byte Staff = 2;

        }
        public static class SalaryType
        {
            public const byte Salary = 1;
            public const byte Wage = 2;

        }
        public static class WageType
        {
            public const byte Day = 1;
            public const byte Hour = 2;
            public const byte Percent = 3;
            public const byte Reading = 4;
            public const byte Trip = 5;
            public const byte Kilometer = 6;
        }
        public static class TaxRateType
        {
            public const byte Exclusive = 1;
            public const byte Inclusive = 2;
            public const byte NoTax = 3;
        }
        public static class AutoNumberType
        {
            public const byte B2C = 1;
            public const byte B2B = 2;
            public const byte Trip = 3;
            public const byte Voucher = 4;
        }
        public static class PrintType
        {
            public const byte Invoice = 1;
        }
        public static class GSTFilingType
        {
            public const byte Output = 1;
            public const byte Input = 2;
            public const byte GSTR1 = 3;
            public const byte GSTR2 = 4;
            public const byte KeralaFloodCess = 5;
        }

        public static class StaffPaymentType
        {
            public const byte Advance = 1;
            public const byte Reimbursement = 2;
            public const byte PaymentReimbursement = 3;
            public const byte Batta = 4;
            public const byte SalaryDue = 5;
        }
        public static class CustomerType
        {
            public const byte Regular = 1;
            public const byte OneTime = 2;
        }
        public static class BattaType
        {
            public const byte Fixed = 1;
            public const byte PerUnit = 2;
            public const byte Percentage = 3;
        }
        public static class UnitOfMeasure
        {
            public const byte Others = 44;
        }
        public static class MenuType
        {
            public const byte Dashboard = 6;
        }
    }
}
