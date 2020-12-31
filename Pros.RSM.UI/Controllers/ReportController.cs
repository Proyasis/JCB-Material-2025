using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Pros.RSM.UI.Controllers
{
    public class ReportController : BaseController
    {
        private IReportService reportService;
        public ISelectListService selectListService;
        public ISharedService sharedService;

        public ReportController(IReportService objReportService, ISelectListService objSelectListService, ISharedService objSharedService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.reportService = objReportService;
            this.selectListService = objSelectListService;
            this.sharedService = objSharedService;
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.DayBook, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult DayBook(long? From, long? To)
        {
            CustomerModel model = new CustomerModel();
            if (From != null)
            {
                model.FromDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(From ?? 0).ToLocalTime();
            }
            else
            {
                model.FromDate = DateTimeUTC.Now;
            }

            if (To != null)
            {
                model.ToDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(To ?? 0).ToLocalTime();
            }
            else
            {
                model.ToDate = DateTimeUTC.Now;
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult GetDayBook(CustomerModel model)
        {
            List<ExpenseModel> ReportList = new List<ExpenseModel>();

            ReportList = reportService.GetDayBook(model);
            ViewBag.OpeningBalance = model.OpeningBalance;
            ViewBag.ClosingBalance = model.ClosingBalance;
            return PartialView(ReportList);
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.IncomeStatement, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult IncomeStatement(long? From, long? To)
        {
            CustomerModel model = new CustomerModel();
            if (From != null)
            {
                model.FromDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(From ?? 0).ToLocalTime();
            }
            else
            {
                model.FromDate = DateTimeUTC.Now;
            }

            if (To != null)
            {
                model.ToDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(To ?? 0).ToLocalTime();
            }
            else
            {
                model.ToDate = DateTimeUTC.Now;
            }

            ViewBag.Customers = selectListService.FillCustomers();
            ViewBag.Vehicles = selectListService.FillVehicle();
            ViewBag.Employees = selectListService.FillStaffs();
            return View(model);
        }
        [HttpGet]
        public IActionResult GetIncomeStatement(DateTime? FromDate, DateTime? ToDate, long? CustomerKey, long? VehicleKey, long? EmployeeKey)
        {
            List<ExpenseModel> ReportList = new List<ExpenseModel>();
            CustomerModel model = new CustomerModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            ReportList = reportService.GetIncomeStatement(model, CustomerKey, VehicleKey, EmployeeKey);
            ViewBag.ClosingBalance = model.ClosingBalance;
            return PartialView(ReportList);
        }

        [HttpGet]
        public IActionResult GetVehicleSummary(DateTime? FromDate, DateTime? ToDate, long? CustomerKey, long? VehicleKey, long? EmployeeKey)
        {
            List<ExpenseModel> ReportList = new List<ExpenseModel>();
            CustomerModel model = new CustomerModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            ReportList = reportService.GetIncomeStatement(model, CustomerKey, VehicleKey, EmployeeKey);
            return Json(ReportList);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.GSTFiling, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult GSTFiling()
        {
            ExpenseModel model = new ExpenseModel();
            model.ExpenseDate = DateTimeUTC.Now;
            ViewBag.HasInput = sharedService.CheckCompanyMenu(MenuConstants.PurchaseInvoice);
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.DayBook, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public string GetGSTFiling(byte Month, short Year, int GSTType)
        {

            var resultString = reportService.GetGSTEFiling(Month, Year, GSTType);

            return resultString;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.BattaSummary, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult BattaSummary()
        {
            TripModel model = new TripModel();
            ViewBag.Customers = selectListService.FillCustomers();
            ViewBag.Employees = selectListService.FillStaffs();
            return View(model);
        }

        [HttpGet]
        public IActionResult GetBattaSummary(DateTime? FromDate, DateTime? ToDate, long? CustomerKey, int? StaffKey, int page, int rows, string sidx, string sord)
        {
            List<TripModel> BattaList = new List<TripModel>();
            TripModel model = new TripModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.DriverKey = StaffKey ?? 0;
            model.CustomerKey = CustomerKey;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            BattaList = reportService.GetBattaSummary(model);
            var totalPage = (int)Math.Ceiling(model.TotalRecords / (float)rows);
            var jsonData = new
            {
                total = totalPage,
                page,
                records = model.TotalRecords,
                rows = BattaList,
                userData = new { model.TotalAmount, model.AmountReceived }
            };
            return Json(jsonData);
        }


        [ActionAuthenticationAttribute(MenuCode = MenuConstants.WorkFlowReport, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult WorkFlowReport()
        {
            TripModel model = new TripModel();
            model.Vehicles = selectListService.FillReadingVehicle();
            model.FromDate = new DateTime(DateTimeUTC.Now.Year, DateTimeUTC.Now.Month, 1);
            model.ToDate = DateTimeUTC.Now;
            return View(model);
        }

        [HttpGet]
        public IActionResult GetWorkFlowReport(DateTime? FromDate, DateTime? ToDate, int? VehicleKey)
        {
            List<dynamic> BattaList = new List<dynamic>();
            TripModel model = new TripModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.VehicleKey = VehicleKey ?? 0;
            BattaList = reportService.GetWorkFlowSummary(model);
            return Json(BattaList);
        }


        [ActionAuthenticationAttribute(MenuCode = MenuConstants.WorkReport, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult WorkReport()
        {
            TripModel model = new TripModel();
            model.Customers = selectListService.FillCustomers();
            model.FromDate = DateTimeUTC.Now;
            model.ToDate = DateTimeUTC.Now;
            return View(model);
        }

        [HttpGet]
        public IActionResult GetWorkReport(DateTime? FromDate, DateTime? ToDate, string CustomerName, long? CustomerKey)
        {
            TripModel model = new TripModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.CustomerName = CustomerName;
            model.CustomerKey = CustomerKey;
            var workList = reportService.GetWorkSummary(model);
            return PartialView(workList);
        }


        [ActionAuthenticationAttribute(MenuCode = MenuConstants.PurchaseReport, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult PurchaseReport()
        {
            PurchaseInvoiceModel model = new PurchaseInvoiceModel();
            model.Suppliers = selectListService.FillSuppliers();
            model.FromDate = DateTimeUTC.Now;
            model.ToDate = DateTimeUTC.Now;
            return View(model);
        }

        [HttpGet]
        public IActionResult GetPurchaseReport(DateTime? FromDate, DateTime? ToDate, string SupplierName, long? SupplierKey)
        {
            PurchaseInvoiceModel model = new PurchaseInvoiceModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.SupplierName = SupplierName;
            model.SupplierKey = SupplierKey;
            var purchaseList = reportService.GetPurchaseReport(model);
            return PartialView(purchaseList);
        }

    }

    [Route("api/[controller]")]
    [ApiController]
    public class ReportApiController : BaseApiController
    {
        private IReportService reportService;

        public ISelectListService selectListService;


        public ReportApiController(IReportService objReportService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.reportService = objReportService;
            this.selectListService = objSelectListService;
        }

        [HttpGet("FillIncomeStatmentDropdown")]
        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.IncomeStatement, ActionCode = ActionConstants.MenuAccess)]
        public JsonResult FillIncomeStatmentDropdown()
        {
            CustomerModel model = new CustomerModel();
            model.FromDate = DateTimeUTC.Now;
            model.ToDate = DateTimeUTC.Now;
            var json = new
            {
                Customers = selectListService.FillCustomers(),
                Vehicles = selectListService.FillVehicle(),
                Employees = selectListService.FillStaffs()
            };
            return new JsonResult(json);
        }
        [HttpGet("GetIncomeStatement")]
        public JsonResult GetIncomeStatement(DateTime? FromDate, DateTime? ToDate, long? CustomerKey, long? VehicleKey, long? EmployeeKey)
        {
            List<ExpenseModel> ReportList = new List<ExpenseModel>();
            CustomerModel model = new CustomerModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            ReportList = reportService.GetIncomeStatement(model, CustomerKey, VehicleKey, EmployeeKey);

            return new JsonResult(new
            {
                results = ReportList
            });
        }

    }
}