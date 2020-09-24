using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Pros.RSM.Business.Models.Security;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.UI
{
    public static class CommonHelper
    {
        public static string GetMonthNameFromNumber(int MonthNumber)
        {
            return System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(MonthNumber);
        }
        public static int CalculateAge(DateTime dateOfBirth)
        {
            int age = 0;
            age = DateTimeUTC.Now.Year - dateOfBirth.Year;
            if (DateTimeUTC.Now.DayOfYear < dateOfBirth.DayOfYear)
                age = age - 1;
            return age;
        }
        public static RSMPrincipalData GetTokenData(string token)
        {
            RSMPrincipalData data = new RSMPrincipalData();

            IdentityModelEventSource.ShowPII = true;

            SecurityToken validatedToken;
            TokenValidationParameters validationParameters = new TokenValidationParameters();

            validationParameters.ValidateLifetime = false;
            validationParameters.ValidateAudience = false;
            validationParameters.ValidateIssuer = false;
            validationParameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(AppSettings.SecurityKey));

            ClaimsIdentity claimsIdentity = (ClaimsIdentity)(new JwtSecurityTokenHandler().ValidateToken(token, validationParameters, out validatedToken)).Identity;

            string UserData = (claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.UserData).Value ?? "").ToString();
            if (UserData != null)
            {
                data = JsonConvert.DeserializeObject<RSMPrincipalData>(UserData);
                if (data == null)
                    data = new RSMPrincipalData();
            }
            else
            {
                data = new RSMPrincipalData();
            }
            string ExpireDate = claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Expiration).Value;
            data.TokenExpire = Convert.ToDateTime((ExpireDate ?? DateTimeUTC.Now.ToString("yyyy-MM-dd")).ToString());
            data.ProductKey = claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;
            data.ApiURL= claimsIdentity.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Uri).Value;
            return data;
        }
    }
}