using Pros.RSM.Business.Models.Security;
using Pros.RSM.Business.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using Proyasis.HRSuite.Business.Models.ViewModels;

namespace Pros.RSM.UI.Provider
{
    public class CookieProvider : ICookieAuthentationProvider
    {
        //private ISerializationProvider _serializationProvider;
        private Int32 UserKey { get; set; }
        private Int16 UserTypeKey { get; set; }
        private string Name { get; set; }

        //public CookieProvider(ISerializationProvider provider)
        //{
        //    _serializationProvider = provider;
        //}

        public HttpCookie CreateCookie(HRSuitePrincipalData data)
        {
            this.UserKey = data.UserKey;
            this.Name = data.Name;
            this.UserTypeKey = data.RoleKey;
            var authTicket = FormsAuthentication.Encrypt(
                new FormsAuthenticationTicket(
                    1,
                    data.Name,
                    DateTimeUTC.Now,
                    DateTimeUTC.Now.AddDays(15),
                    true,
                       data.Serialize()
                    )
                );
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, authTicket);
            return cookie;
        }
        public HRSuitePrincipalData GetCookie(HttpCookie coockie)
        {
            try
            {
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(coockie.Value);
                coockie.Expires = ticket.Expiration;
                HRSuitePrincipalData userData = ticket.UserData.Deserialize<HRSuitePrincipalData>();
                return userData;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void DeleteCookie(HttpRequestBase request, HttpResponseBase Response)
        {
            if (request.Cookies[FormsAuthentication.FormsCookieName] != null)
            {
                HttpCookie formsCookie = new HttpCookie(FormsAuthentication.FormsCookieName, "");
                formsCookie.Expires = DateTimeUTC.Now.AddDays(-1);
                Response.Cookies.Add(formsCookie);
            }
        }
    }
}
