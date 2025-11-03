using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using Pros.RSM.Data.DBContext;
using System.Linq;
using Pros.RSM.Business.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Pros.RSM.UI.Controllers
{
    public class DashboardController : BaseController
    {
        private IDashboardService dashboardService;
        public ISelectListService selectListService;
        public ISharedService sharedService;
        private readonly RSMContext dbContext;
        public DashboardController(IDashboardService objDashboardService, ISelectListService objSelectListService, ISharedService objSharedService, IStaffService objStaffService, IToastNotification objToastNotification,RSMContext context ) : base(objStaffService, objToastNotification)
        {
            this.dashboardService = objDashboardService;
            this.selectListService = objSelectListService;
            this.sharedService = objSharedService;
            this.dbContext = context;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Dashboard, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult Index()
        {
            return View();
        }

        public JsonResult GetDashboardData(string type, DateTime? FromDate, DateTime? ToDate,
       DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey)
        {
            var result = GetDashboardDataInternal(type, FromDate, ToDate, PrevFromDate, PrevToDate, StaffKey, VehicleKey);
            return Json(result);
        }

        private dynamic GetDashboardDataInternal(string type, DateTime? FromDate, DateTime? ToDate,
            DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey)
        {
            dynamic data = null;
            var startTime = DateTime.Now; 
            try
            {
                if (StaffKey == null &&
                    (new short[] { DbConstants.Designation.Driver, DbConstants.Designation.Operator })
                    .Contains(DbConstants.User.DesignationKey))
                {
                    StaffKey = DbConstants.User.StaffKey;
                }
                dbContext.Database.SetCommandTimeout(3); 
                dbContext.LoadStoredProc("dbo.spDashboard")
                    .WithSqlParam("type", type)
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                    .WithSqlParam("StaffKey", StaffKey)
                    .WithSqlParam("VehicleKey", VehicleKey)
                    .WithSqlParam("FromDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = FromDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("ToDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = ToDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("PrevFromDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = PrevFromDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("PrevToDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = PrevToDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("@DateToday", DateTimeUTC.Now.ToString("yyyy-MM-dd"))
                    .WithSqlParam("@DateTomorrow", DateTimeUTC.Tomorrow.ToString("yyyy-MM-dd"))
                    .ExecuteStoredProc(handler =>
                    {
                        data = handler.ReadToDynamicList<dynamic>() as dynamic;
                    });

                var duration = (DateTime.Now - startTime).TotalSeconds;
                Console.WriteLine($"[DEBUG] spDashboard executed in {duration} sec, Rows = {(data != null ? data.Count : 0)}");

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return null;
            }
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