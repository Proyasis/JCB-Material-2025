using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.Security;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.UI;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.UI.Controllers
{
    public class LoginController : BaseController
    {
        private ILoginService loginService;
        public ISharedService sharedService;

        public LoginController(ILoginService objLoginService, ISharedService objSharedService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.loginService = objLoginService;
            this.sharedService = objSharedService;
        }

        public IActionResult Index()
        {
            LoginModel model = new LoginModel();


            return View(model);
        }
        public async Task<IActionResult> Login(LoginModel model)
        {
            var loginModel = model;
            if (!String.IsNullOrEmpty(model.LoginUserName) && !String.IsNullOrEmpty(model.LoginPassword))
            {
                if (model.UserPrincipalData != null && model.UserPrincipalData.TokenString != null)
                    model.UserPrincipalData = CommonHelper.GetTokenData(model.UserPrincipalData.TokenString);
                DateTime DecryptLockedDate = model.UserPrincipalData.TokenExpire ?? DateTimeUTC.Now;

                DateTime currentDate = DateTimeUTC.Now.Date;

                if (model.UserPrincipalData.TokenExpire != null && currentDate > model.UserPrincipalData.TokenExpire)
                {
                    ActivationModel activationModel = new ActivationModel();
                    activationModel.ActivationKey = model.UserPrincipalData.ProductKey;
                    model.UserPrincipalData.TokenString = GetTokenString(activationModel);
                    if (model.UserPrincipalData.TokenString != null)
                    {
                        ViewBag.TokenString = model.UserPrincipalData.TokenString;
                        model.UserPrincipalData = CommonHelper.GetTokenData(model.UserPrincipalData.TokenString);
                    }
                }

                loginModel = loginService.AttemptLogin(model);

                if (loginModel.LoginSuccess)
                {
                    var claims = new List<Claim>
                   {
                       new Claim(ClaimTypes.NameIdentifier,loginModel.User.UserKey.ToString()),
                       new Claim(ClaimTypes.Name,(loginModel.User.StaffName??"")),
                       new Claim(ClaimTypes.Email,(loginModel.User.EmailAddress??"")),
                       new Claim(ClaimTypes.PrimarySid,(loginModel.User.RowKey).ToString()),
                       new Claim(ClaimTypes.Role,(loginModel.User.RoleKey??0).ToString()),
                       new Claim(ClaimTypes.Sid,((loginModel.User.DesignationKey??0)).ToString()),
                       new Claim(ClaimTypes.GroupSid,(loginModel.User.CompanyKey??0).ToString()),
                       new Claim(ClaimTypes.Spn,loginModel.User.CompanyName??""),
                       new Claim(ClaimTypes.Upn,(loginModel.User.IsGSTIN).ToString())
                   };
                    var Identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(Identity);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
                    {
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
                        IsPersistent = true,
                        AllowRefresh = false
                    });

                    //if (loginModel.NeedsPasswordChange)
                    //    return RedirectToAction("ChangePassword", new { userName = model.LoginUsername });
                    ViewBag.TokenString = model.UserPrincipalData.TokenString;
                    if (string.IsNullOrEmpty(model.ReturnUrl))
                    {
                      
                        //UserPermissionViewModel permissionModel = new UserPermissionViewModel();
                        //permissionModel.MenuCode = MenuConstants.Dashboard;
                        //permissionModel.ActionCode = ActionConstants.MenuAccess;
                        //if ((new short[] { DbConstants.Designation.Driver, DbConstants.Designation.Operator }).Contains(loginModel.User.DesignationKey??0))
                        //{

                        //    if (sharedService.CheckCompanyMenu(MenuConstants.Dashboard) && this.actionPermisionService.CheckUserPermission(permissionModel).IsSuccessful)
                        //    {
                        //        return RedirectToAction("Index", "Dashboard");
                        //    }
                        //    else
                        //    {
                        //        permissionModel.MenuCode = MenuConstants.Trip;
                        //        permissionModel.ActionCode = ActionConstants.MenuAccess;
                        //        if (this.actionPermisionService.CheckUserPermission(permissionModel).IsSuccessful)
                        //        {
                        //            return RedirectToAction("TripList", "Trip");
                        //        }
                        //        else
                        //        {
                        //            return RedirectToAction("Index", "Home");
                        //        }
                        //    }


                        //}
                        //else
                        //{
                        //    if (sharedService.CheckCompanyMenu(MenuConstants.Dashboard) && (loginModel.User.RoleKey == DbConstants.Role.Admin || this.actionPermisionService.CheckUserPermission(permissionModel).IsSuccessful))
                        //    {
                        //        return RedirectToAction("Index", "Dashboard");
                        //    }
                        //    else
                        //    {
                        //        return RedirectToAction("Index", "Home");
                        //    }
                        //}
                        return RedirectToAction("Index", "Home");
                    }
                    else
                        return Redirect(model.ReturnUrl);
                }
            }

            //var model = new LoginModel();
            model.FailedLogin = true;
            model.Message = loginModel.Message;

            return View("Index", model);
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Login");
        }
        public IActionResult ChangePassword()
        {
            ChangePasswordModel model = new ChangePasswordModel();
            return PartialView(model);
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordModel model)
        {
            if (ModelState.IsValid)
            {
                model = loginService.ChangePassword(model);

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }

                model.Message = "";
                return PartialView(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(model);
        }

        [HttpGet]
        public IActionResult CheckPasswordExists(string OldPassword)
        {
            LoginModel model = new LoginModel();
            model = loginService.CheckPasswordExists(OldPassword);
            return Json(model.IsSuccessful);
        }

        public IActionResult Activation(string key)
        {
            ActivationModel model = new ActivationModel();
            if (key != null)
            {
                model.ActivationKey = key;
                string TokenString = GetTokenString(model);
                if (TokenString != null)
                {
                    LoginModel objViewModel = new LoginModel();
                    objViewModel.UserPrincipalData = new RSMPrincipalData();
                    objViewModel.UserPrincipalData.TokenString = TokenString;
                    return View("Index", objViewModel);
                }
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult Activation(ActivationModel model)
        {
            string TokenString = GetTokenString(model);
            if (TokenString != null)
            {
                LoginModel objViewModel = new LoginModel();
                objViewModel.UserPrincipalData = new RSMPrincipalData();
                objViewModel.UserPrincipalData.TokenString = TokenString;
                return View("Index", objViewModel);
            }
            return View(model);
        }

        private string GetTokenString(ActivationModel model)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(AppSettings.ActivationAPI);
            var myContent = JsonConvert.SerializeObject(model);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            // Add an Accept header for JSON format.    
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            // List all Names.    
            HttpResponseMessage response = client.PostAsync("api/Activation/", byteContent).Result;  // Blocking call!    
            if (response.IsSuccessStatusCode)
            {
                var tokenData = response.Content.ReadAsAsync<RSMPrincipalData>().Result;
                return tokenData.TokenString;

            }
            else
            {
                Console.WriteLine("{0} ({1})", (int)response.StatusCode, response.ReasonPhrase);
            }
            return null;
        }

    }
}

namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginApiController : ControllerBase
    {
        private ILoginService loginService;

        public LoginApiController(ILoginService objLoginService)
        {
            this.loginService = objLoginService;
        }
        [HttpPost("Login")]
        public ActionResult<LoginModel> Login([FromBody]LoginModel model)
        {

            try
            {

                if (!String.IsNullOrEmpty(model.LoginUserName) && !String.IsNullOrEmpty(model.LoginPassword))
                {

                    model = loginService.AttemptLogin(model);
                    if (model.UserPrincipalData != null)
                    {
                        var tokenHandler = new JwtSecurityTokenHandler();
                        var key = Encoding.ASCII.GetBytes(AppSettings.SecurityKey);
                        var tokenDescriptor = new SecurityTokenDescriptor
                        {
                            Subject = new ClaimsIdentity(new Claim[]
                            {
                       new Claim(ClaimTypes.NameIdentifier,model.User.UserKey.ToString()),
                       new Claim(ClaimTypes.Name,(model.User.StaffName??"")),
                       new Claim(ClaimTypes.Email,(model.User.EmailAddress??"")),
                       new Claim(ClaimTypes.PrimarySid,(model.User.RowKey).ToString()),
                       new Claim(ClaimTypes.Role,(model.User.RoleKey??0).ToString()),
                       new Claim(ClaimTypes.Sid,((model.User.DesignationKey??0)).ToString()),
                       new Claim(ClaimTypes.GroupSid,(model.User.CompanyKey??0).ToString()),
                       new Claim(ClaimTypes.Spn,model.User.CompanyName??""),
                       new Claim(ClaimTypes.Upn,(model.User.IsGSTIN).ToString())
                            }),
                            Expires = DateTime.UtcNow.AddDays(7),
                            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                        };
                        var token = tokenHandler.CreateToken(tokenDescriptor);
                        var tokenString = tokenHandler.WriteToken(token);
                        model.UserPrincipalData.TokenString = tokenString;
                        model.UserPrincipalData.TokenExpire = tokenDescriptor.Expires;
                    }

                }
            }
            catch (Exception ex)
            {
                model.Message = ex.GetBaseException().Message;
            }


            // return basic user info (without password) and token to store client side

            model.Message = model.Message;

            return Ok(model);
        }

        [HttpGet("CheckPasswordExists")]
        public ActionResult<LoginModel> CheckPasswordExists(string Password)
        {
            LoginModel model = new LoginModel();
            if (ModelState.IsValid)
            {
                model = loginService.CheckPasswordExists(Password);

                return model;
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return model;
        }
        [HttpPost("ChangePassword")]
        public ActionResult<ChangePasswordModel> ChangePassword([FromBody]ChangePasswordModel model)
        {
            if (ModelState.IsValid)
            {
                model = loginService.ChangePassword(model);

                return model;
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return model;
        }
        [HttpPost("Activation")]
        public ActionResult<RSMPrincipalData> Activation([FromBody]ActivationModel model)
        {
            LoginModel objViewModel = new LoginModel();
            string TokenString = GetTokenString(model);
            if (TokenString != null)
            {
                objViewModel.UserPrincipalData = new RSMPrincipalData();
                objViewModel.UserPrincipalData.TokenString = TokenString;
                objViewModel.UserPrincipalData.ApiURL = CommonHelper.GetTokenData(objViewModel.UserPrincipalData.TokenString).ApiURL;
            }
            return objViewModel.UserPrincipalData;
        }
        private string GetTokenString(ActivationModel model)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(AppSettings.ActivationAPI);
            var myContent = JsonConvert.SerializeObject(model);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            // Add an Accept header for JSON format.    
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            // List all Names.    
            HttpResponseMessage response = client.PostAsync("api/Activation/", byteContent).Result;  // Blocking call!    
            if (response.IsSuccessStatusCode)
            {
                var tokenData = response.Content.ReadAsAsync<RSMPrincipalData>().Result;
                return tokenData.TokenString;

            }
            else
            {
                Console.WriteLine("{0} ({1})", (int)response.StatusCode, response.ReasonPhrase);
            }
            return null;
        }

    }

    //[ValidateAntiForgeryToken]

}