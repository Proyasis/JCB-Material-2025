using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.UI.Models;
using System;
using System.Diagnostics;
using System.Linq;

namespace Pros.RSM.UI.Controllers
{
    public class HomeController : BaseController
    {
        public ISharedService sharedService;
        public HomeController(ISharedService objSharedService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.sharedService = objSharedService;
        }
        public IActionResult Index()
        {

            UserPermissionViewModel permissionModel = new UserPermissionViewModel();
            permissionModel.MenuCode = MenuConstants.Dashboard;
            permissionModel.ActionCode = ActionConstants.MenuAccess;

            if ((new short[] { DbConstants.Designation.Driver, DbConstants.Designation.Operator }).Contains(DbConstants.User.DesignationKey))
            {

                if (sharedService.CheckCompanyMenu(MenuConstants.Dashboard) && this.actionPermisionService.CheckUserPermission(permissionModel).IsSuccessful)
                {
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    permissionModel.MenuCode = MenuConstants.Trip;
                    permissionModel.ActionCode = ActionConstants.MenuAccess;
                    if (this.actionPermisionService.CheckUserPermission(permissionModel).IsSuccessful)
                    {
                        return RedirectToAction("TripList", "Trip");
                    }
                }

            }
            else
            {
                if (sharedService.CheckCompanyMenu(MenuConstants.Dashboard) && (DbConstants.User.RoleKey == DbConstants.Role.Admin || this.actionPermisionService.CheckUserPermission(permissionModel).IsSuccessful))
                {
                    return RedirectToAction("Index", "Dashboard");
                }

            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
