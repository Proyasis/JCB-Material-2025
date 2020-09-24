using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Pros.RSM.Business.Models.Security;

namespace Pros.RSM.UI.Provider
{
    public interface ICookieAuthentationProvider
    {
        HttpContext.Request CreateCookie(HRSuitePrincipalData data);
        void DeleteCookie(HttpRequestBase request, HttpResponseBase Response);
        HRSuitePrincipalData GetCookie(HttpCookie coockie);
    }
}
