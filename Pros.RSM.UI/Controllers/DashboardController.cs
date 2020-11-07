using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Pros.RSM.UI.Controllers
{
    public class DashboardController : BaseController
    {
        private IDashboardService dashboardService;
        public ISelectListService selectListService;
        public ISharedService sharedService;

        public DashboardController(IDashboardService objDashboardService, ISelectListService objSelectListService, ISharedService objSharedService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.dashboardService = objDashboardService;
            this.selectListService = objSelectListService;
            this.sharedService = objSharedService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Dashboard, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetDashboardData(string type, DateTime? FromDate, DateTime? ToDate, DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey)
        {
            dynamic result = null;
            result = dashboardService.GetDashboardData(type, FromDate, ToDate, PrevFromDate, PrevToDate, StaffKey, VehicleKey);

            return Json(result);
        }
        [HttpGet]
        public JsonResult GetDashboardListData(string type, DateTime? FromDate, DateTime? ToDate, DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey)
        {
            List<dynamic> resultList = new List<dynamic>(); ;
            resultList = dashboardService.GetDashboardData(type, FromDate, ToDate, PrevFromDate, PrevToDate, StaffKey, VehicleKey);

            return Json(resultList);
        }
    }
}