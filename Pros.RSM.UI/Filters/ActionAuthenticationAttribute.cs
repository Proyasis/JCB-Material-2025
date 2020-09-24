using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.Security;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Services;
using Pros.RSM.UI.Controllers;

namespace Pros.RSM.UI
{
    public class ActionAuthenticationAttribute : ActionFilterAttribute
    {

        public string ActionCode { get; set; }
        public string MenuCode { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            var descriptor = filterContext?.ActionDescriptor as ControllerActionDescriptor;
            var filterAttribute = descriptor.MethodInfo.GetCustomAttributes(inherit: true);
            if (filterAttribute != null && descriptor != null)
            {
                //foreach (ActionAuthenticationAttribute attr in filterAttribute)
                //{
                //    MenuCode = attr.MenuCode;
                //    ActionCode = attr.ActionCode;
                //}

                bool allowed = false;

                if (DbConstants.User.RoleKey != DbConstants.Role.Admin)
                {
                    UserPermissionViewModel model = new UserPermissionViewModel();
                    if (ActionCode == ActionConstants.AddEdit)
                    {
                        var id = DecryptParameters(filterContext).Select(row => row.Value).FirstOrDefault();
                        if (id == null || (id ?? "0").ToString() == "0")
                        {
                            model.ActionCode = ActionConstants.Add;
                        }
                        else
                        {
                            model.ActionCode = ActionConstants.Edit;
                        }
                    }
                    else
                    {
                        model.ActionCode = ActionCode;
                    }
                    model.MenuCode = MenuCode;
                    var baseController = (BaseController)filterContext.Controller;

                    model=baseController.actionPermisionService.CheckUserPermission(model);
                    allowed = model.IsSuccessful;
                    if (!allowed)
                    {

                        //if (baseController != null)
                        //    baseController.Toastr = (baseController.TempData["Toastr"] as Toastr) ?? new Toastr();

                        var isAjax = filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || filterContext.HttpContext.Request.Headers.Where(x => x.Key.ToLower() == "authentication").Any();
                        if (isAjax)
                        {
                            var response = filterContext.HttpContext.Response;
                            response.Headers.Add("X-NToastNotify-Title", UIResources.AccessDenied);
                            response.Headers.Add("X-NToastNotify-Type", ToastType.Error.ToString());
                            response.Headers.Add("X-NToastNotify-Messages", string.Format(UIResources.ActionPermisionMessage, model.ActionName, model.MenuName));
                            filterContext.Result = new EmptyResult();
                        }
                        else
                        {
                            baseController.AddToastMessage(UIResources.AccessDenied, string.Format(UIResources.ActionPermisionMessage, model.ActionName, model.MenuName), ToastType.Error);

                            if (filterContext.HttpContext.Request.Headers["Referer"].FirstOrDefault() != null)
                            {
                                filterContext.Result = new RedirectResult(filterContext.HttpContext.Request.Headers["Referer"].ToString(), false);
                                // baseController.TempData["Toastr"] = baseController.Toastr;

                            }
                            else
                            {
                                // baseController.ViewData["Toastr"] = baseController.Toastr;
                                filterContext.Result = new EmptyResult();
                            }
                        }

                    }
                }
            }
        }


        //public void OnAuthorization(AuthorizationFilterContext filterContext)
        //{
        //    IEmployeeUserPermissionService employeeUserPermissionService = new EmployeeUserPermissionService();

        //    var filterAttribute = filterContext.ActionDescriptor.GetFilterAttributes(true)
        //                            .Where(a => a.GetType() == typeof(ActionAuthenticationAttribute));
        //    var descriptor = filterContext?.ActionDescriptor as ControllerActionDescriptor;
        //    if (filterAttribute != null&& descriptor!=null)
        //    {
        //        foreach (ActionAuthenticationAttribute attr in filterAttribute)
        //        {
        //            MenuCode = attr.MenuCode;
        //            ActionCode = attr.ActionCode;
        //        }

        //        bool allowed = false;

        //        if (DbConstants.User.UserKey != DbConstants.AdminUserKey)
        //        {
        //            UserPermissionViewModel model = new UserPermissionViewModel();
        //            if (ActionCode == ActionConstants.AddEdit)
        //            {
        //                var id = DecryptParameters(filterContext).Select(row => row.Value).FirstOrDefault();
        //                if (id == null || (id ?? "0").ToString() == "0")
        //                {
        //                    model.ActionCode = ActionConstants.Add;
        //                }
        //                else
        //                {
        //                    model.ActionCode = ActionConstants.Edit;
        //                }
        //            }
        //            else
        //            {
        //                model.ActionCode = ActionCode;
        //            }
        //            model.MenuCode = MenuCode;

        //            allowed = employeeUserPermissionService.CheckUserPermission(model);
        //            if (!allowed)
        //            {
        //                var baseController = ((BaseController)descriptor.ControllerTypeInfo);
        //                if (baseController != null)
        //                    baseController.Toastr = (baseController.TempData["Toastr"] as Toastr) ?? new Toastr();
        //                var isAjax = filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest"
        //                if (isAjax)
        //                {
        //                    var response = filterContext.HttpContext.Response;

        //                    response.Headers.Add("X-Message-Type", ToastType.Error.ToString());
        //                    response.Headers.Add("X-Message-Title", UIResources.AccessDenied);
        //                    response.Headers.Add("X-Message", UIResources.ActionPermisionMessage);
        //                    filterContext.Result = new EmptyResult();
        //                }
        //                else
        //                {
        //                    baseController.AddToastMessage(UIResources.AccessDenied, UIResources.ActionPermisionMessage, ToastType.Error);

        //                    if (filterContext.HttpContext.Request.Headers["Referer"].FirstOrDefault() != null)
        //                    {
        //                        filterContext.Result = new RedirectResult(filterContext.HttpContext.Request.Headers["Referer"].ToString(), false);
        //                        baseController.TempData["Toastr"] = baseController.Toastr;

        //                    }
        //                    else
        //                    {
        //                        baseController.ViewData["Toastr"] = baseController.Toastr;
        //                        filterContext.Result = new EmptyResult();
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}


        private Dictionary<string, object> DecryptParameters(ActionExecutingContext filterContext)
        {
            try
            {
                Dictionary<string, object> decryptedParameters = new Dictionary<string, object>();
                //if (filterContext.HttpContext.Request.QueryString.Value.Get("q") != null)
                //{
                //    string encryptedQueryString = HttpContext.Current.Request.QueryString.Get("q");
                //    encryptedQueryString = encryptedQueryString.Replace(" ", "+");
                //    string decrptedString = CryptographicHelper.DecryptFromBase64String(encryptedQueryString.ToString(), DbConstants.EncryptionKey);
                //    string[] paramsArrs = decrptedString.Split('&');

                //    var ActionInfo = filterContext.ActionDescriptor;
                //    var pars = ActionInfo.Parameters.Select(row => new { row.Name, row.ParameterType });

                //    for (int i = 0; i < paramsArrs.Length; i++)
                //    {
                //        string[] paramArr = paramsArrs[i].Split('=');
                //        var param = ActionInfo.Parameters.Where(row => row.Name == paramArr[0]).FirstOrDefault();
                //        var paramValue = String.IsNullOrEmpty(paramArr[1]) ? null : TryConvertTo(param.ParameterType, paramArr[1]);
                //        decryptedParameters.Add(paramArr[0], paramValue);
                //    }
                //}
                //else
                //{
                var param = filterContext.RouteData.Values["id"];
                decryptedParameters.Add("id", param);
                //}
                return decryptedParameters;
            }
            catch (Exception e)
            {
                return new Dictionary<string, object>();
            }
        }

        private Object TryConvertTo(Type type, string input)
        {
            Object result = null;
            var t = type;
            try
            {


                if (t.IsGenericType && t.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
                {
                    if (input == null)
                    {
                        return null;
                    }

                    t = Nullable.GetUnderlyingType(t);
                }
            }
            catch
            {
            }

            return Convert.ChangeType(input, t); ;
        }

    }
    public class ActionAuthenticationApiAttribute : ActionFilterAttribute
    {
        public string ActionCode { get; set; }
        public string MenuCode { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            var descriptor = filterContext?.ActionDescriptor as ControllerActionDescriptor;
            var filterAttribute = descriptor.MethodInfo.GetCustomAttributes(inherit: true);
            if (filterAttribute != null && descriptor != null)
            {
                //foreach (ActionAuthenticationAttribute attr in filterAttribute)
                //{
                //    MenuCode = attr.MenuCode;
                //    ActionCode = attr.ActionCode;
                //}

                bool allowed = false;

                if (DbConstants.User.RoleKey != DbConstants.Role.Admin)
                {
                    UserPermissionViewModel model = new UserPermissionViewModel();
                    if (ActionCode == ActionConstants.AddEdit)
                    {
                        var id = DecryptParameters(filterContext).Select(row => row.Value).FirstOrDefault();
                        if (id == null || (id ?? "0").ToString() == "0")
                        {
                            model.ActionCode = ActionConstants.Add;
                        }
                        else
                        {
                            model.ActionCode = ActionConstants.Edit;
                        }
                    }
                    else
                    {
                        model.ActionCode = ActionCode;
                    }
                    model.MenuCode = MenuCode;
                    var baseController = ((BaseApiController)filterContext.Controller);

                    model = baseController.actionPermisionService.CheckUserPermission(model);
                    allowed = model.IsSuccessful;
                    if (!allowed)
                    {

                        var response = filterContext.HttpContext.Response;
                        response.Headers.Add("X-NToastNotify-Title", UIResources.AccessDenied);
                        response.Headers.Add("X-NToastNotify-Type", ToastType.Error.ToString());
                        response.Headers.Add("X-NToastNotify-Messages", string.Format(UIResources.ActionPermisionMessage, model.ActionName, model.MenuName));
                        filterContext.Result = new UnauthorizedResult();


                    }
                }
            }
        }

        private Dictionary<string, object> DecryptParameters(ActionExecutingContext filterContext)
        {
            try
            {
                Dictionary<string, object> decryptedParameters = new Dictionary<string, object>();
                //if (filterContext.HttpContext.Request.QueryString.Value.Get("q") != null)
                //{
                //    string encryptedQueryString = HttpContext.Current.Request.QueryString.Get("q");
                //    encryptedQueryString = encryptedQueryString.Replace(" ", "+");
                //    string decrptedString = CryptographicHelper.DecryptFromBase64String(encryptedQueryString.ToString(), DbConstants.EncryptionKey);
                //    string[] paramsArrs = decrptedString.Split('&');

                //    var ActionInfo = filterContext.ActionDescriptor;
                //    var pars = ActionInfo.Parameters.Select(row => new { row.Name, row.ParameterType });

                //    for (int i = 0; i < paramsArrs.Length; i++)
                //    {
                //        string[] paramArr = paramsArrs[i].Split('=');
                //        var param = ActionInfo.Parameters.Where(row => row.Name == paramArr[0]).FirstOrDefault();
                //        var paramValue = String.IsNullOrEmpty(paramArr[1]) ? null : TryConvertTo(param.ParameterType, paramArr[1]);
                //        decryptedParameters.Add(paramArr[0], paramValue);
                //    }
                //}
                //else
                //{
                var param = filterContext.RouteData.Values["id"];
                decryptedParameters.Add("id", param);
                //}
                return decryptedParameters;
            }
            catch (Exception e)
            {
                return new Dictionary<string, object>();
            }
        }

        private Object TryConvertTo(Type type, string input)
        {
            Object result = null;
            var t = type;
            try
            {


                if (t.IsGenericType && t.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
                {
                    if (input == null)
                    {
                        return null;
                    }

                    t = Nullable.GetUnderlyingType(t);
                }
            }
            catch
            {
            }

            return Convert.ChangeType(input, t); ;
        }

    }
}