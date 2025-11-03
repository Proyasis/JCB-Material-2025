using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using Pros.RSM.Data.DBContext;
using Pros.RSM.Business.Extensions;
using System.Data.Common;
using System.Linq;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Pros.RSM.Business.Models.Resources;
using Newtonsoft.Json;

namespace Pros.RSM.UI.Controllers
{
    public class ReportController : BaseController
    {
        private IReportService reportService;
        public ISelectListService selectListService;
        public ISharedService sharedService;
        private readonly IVehicleTypeService _vehicleTypeService;
        private readonly string _connectionString;

        private RSMContext dbContext;
        public ReportController(
     IReportService objReportService,
     ISelectListService objSelectListService,
     ISharedService objSharedService,
     IStaffService objStaffService,
     IToastNotification objToastNotification,
     RSMContext dbContext, IVehicleTypeService vehicleTypeService, IConfiguration configuration) 
     : base(objStaffService, objToastNotification)
        {
            this.reportService = objReportService;
            this.selectListService = objSelectListService;
            this.sharedService = objSharedService;
            this.dbContext = dbContext;
            _vehicleTypeService = vehicleTypeService;
            _connectionString = configuration.GetConnectionString("RSMConnection");
        }


        [HttpGet]
        public IActionResult GetVehiclesByType(short vehicleTypeKey)
        {
            var vehicles = dbContext.Vehicle
                .Where(row => row.CompanyKey == DbConstants.User.CompanyKey &&
                              row.IsActive &&
                              row.VehicleTypeKey == vehicleTypeKey)
                .OrderBy(row => row.VehicleName)
                .Select(row => new
                {
                    RowKey = row.RowKey,
                    VehicleName = row.VehicleName + " " + (row.RegistrationNumber ?? "")
                })
                .ToList();

            // 🔑 Newtonsoft.Json serializer
            var json = JsonConvert.SerializeObject(vehicles);
            return Content(json, "application/json");
        }

        private void LogVehicles(List<SelectListModel> vehicles)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Log Error: " + ex.Message);
            }
        }

        public List<SelectListModel> FillVehicleById(short VehicleTypeKey)
        {
            return dbContext.Vehicle
                .Where(row => row.CompanyKey == DbConstants.User.CompanyKey &&
                              row.IsActive &&
                              row.VehicleTypeKey == VehicleTypeKey)
                .OrderBy(row => row.VehicleName + UIResources.BlankSpace + (row.RegistrationNumber ?? ""))
                .Select(row => new SelectListModel
                {
                    RowKey = row.RowKey,
                    Text = row.VehicleName + UIResources.BlankSpace + (row.RegistrationNumber ?? "")
                }).ToList();
        }

        [HttpGet]
        public IActionResult Material(
      DateTime? FromDate,
      DateTime? ToDate,
      string CustomerName,
      long? CustomerKey,
      long? SiteKey,
      long? VehicleKey,
      long? MaterialTypeKey)
        {
          
            var model = new TripModel
            {
                FromDate = FromDate ?? new DateTime(DateTimeUTC.Now.Year, DateTimeUTC.Now.Month, 1),
                ToDate = ToDate ?? DateTimeUTC.Now,
                Customers = selectListService.FillCustomers(),
                MaterialTypes = selectListService.FillMaterialTypes(),
                Vehicles = _vehicleTypeService
                    .GetAllVehicleType("")
                    .Where(v => v.IsActive)
                    .Select(v => new SelectListModel
                    {
                        RowKey = v.RowKey,
                        Text = v.VehicleTypeName
                    })
                    .ToList(),
                SiteKey = SiteKey
            };

            // 🔹 Base query
            var trips = dbContext.Trip.AsQueryable();

            // 🔹 Date filter
            if (model.FromDate.HasValue && model.ToDate.HasValue)
            {
                DateTime from = model.FromDate.Value.Date;
                DateTime to = model.ToDate.Value.Date.AddDays(1).AddTicks(-1);
                trips = trips.Where(t => t.TripDate >= from && t.TripDate <= to);
            }

            // 🔹 Customer filter
            if (CustomerKey.HasValue && CustomerKey.Value > 0)
                trips = trips.Where(t => t.CustomerKey == CustomerKey.Value);

            // 🔹 Site filter
            if (SiteKey.HasValue && SiteKey.Value > 0)
                trips = trips.Where(t => t.SiteKey == SiteKey.Value);

            // 🔹 Vehicle filter
            if (VehicleKey.HasValue && VehicleKey.Value > 0)
                trips = trips.Where(t => t.VehicleKey == VehicleKey.Value);

            // 🔹 Material filter
            if (MaterialTypeKey.HasValue && MaterialTypeKey.Value > 0)
                trips = trips.Where(t => t.MaterialTypeKey == MaterialTypeKey.Value);

            // 🔹 Join + Projection
            var customerAmounts = (from t in trips
                                   join c in dbContext.Customer on t.CustomerKey equals c.RowKey
                                   join m1 in dbContext.Material on t.MaterialTypeKey equals m1.Id
                                   join m2 in dbContext.Material on t.MaterialUnitTypeKey equals m2.Id
                                   join v in dbContext.Vehicle on t.VehicleKey equals v.RowKey
                                   join vt in dbContext.VehicleType on v.VehicleTypeKey equals vt.RowKey
                                   join st in dbContext.Site on t.SiteKey equals st.RowKey
                                   select new
                                   {
                                       c.CustomerName,
                                       t.Amount,
                                       t.TotalUnit,
                                       t.TotalMaterialAmount,
                                       t.TripDate,
                                       st.SiteName,
                                       MaterialTypeName = m1.MaterialTypeName,
                                       UnitName = m2.UnitName,
                                       VehicleName = v.VehicleName,
                                       VehicleTypeName = vt.VehicleTypeName
                                   }).ToList();

            // 🔹 Only valid amounts
            model.CustomerAmounts = customerAmounts
                .Where(x => !string.IsNullOrEmpty(x.Amount) && decimal.TryParse(x.Amount, out var amt) && amt > 0)
                .Select(x => new CustomerAmountVM
                {
                    CustomerName = x.CustomerName,
                    Amount = x.Amount,
                    TripDate = x.TripDate,
                    MaterialTypeName = x.MaterialTypeName,
                    SiteName = x.SiteName,
                    TotalUnit = x.TotalUnit,
                    TotalMaterialAmount = x.TotalMaterialAmount,
                    UnitName = x.UnitName,
                    VehicleName = x.VehicleName,
                    VehicleTypeName = x.VehicleTypeName
                })
                .ToList();

            return View(model);
        }



        [HttpGet]
        public IActionResult GetWorkReport(DateTime? FromDate, DateTime? ToDate, string CustomerName, long? CustomerKey, long? SiteKey)
          {
            TripModel model = new TripModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.CustomerName = CustomerName;
            model.CustomerKey = CustomerKey;
            model.SiteKey = SiteKey;
            var workList = GetWorkSummary(model);
            return PartialView(workList);
        }
        public List<TripModel> GetWorkSummary(TripModel model)
        {
            try
            {
                List<TripModel> lstTrip = new List<TripModel>();

                dbContext.LoadStoredProc("spWorkReport")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                    .WithSqlParam("CustomerKey", model.CustomerKey)
                   .WithSqlParam("SiteKey", model.SiteKey)

                    .WithSqlParam("CustomerName", model.CustomerName.likeBoth())
                    .WithSqlParam("FromDate", (dbParam) =>
                    {
                        dbParam.DbType = System.Data.DbType.String;
                        dbParam.Value = model.FromDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("ToDate", (dbParam) =>
                    {
                        dbParam.DbType = System.Data.DbType.String;
                        dbParam.Value = model.ToDate?.ToString("yyyy-MM-dd");
                    })
                    .ExecuteStoredProc((handler) =>
                    {
                        lstTrip = handler.ReadToList<TripModel>() as List<TripModel>;
                    });


             

                return lstTrip;
            }
            catch (Exception ex)
            {
              
                return new List<TripModel>();
            }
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
            ViewBag.StaffName = User.Identity?.Name;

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
            model.Customers = selectListService.FillCustomers();
            ViewBag.Employees = selectListService.FillStaffs();
            return View(model);
        }

        [HttpGet]
        public IActionResult GetBattaSummary(DateTime? FromDate, DateTime? ToDate, long? CustomerKey,long? SiteKey, int? StaffKey, int page, int rows, string sidx, string sord)
        {
            List<TripModel> BattaList = new List<TripModel>();
            TripModel model = new TripModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.DriverKey = StaffKey ?? 0;
            model.CustomerKey = CustomerKey;
            model.SiteKey = SiteKey;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            BattaList = GetBattaSummary(model);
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

        public List<TripModel> GetBattaSummary(TripModel model)
        {
            try
            {
                var Take = model.PageSize;
                var skip = (model.PageIndex - 1) * model.PageSize;


                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }

                List<TripModel> lstBatta = new List<TripModel>();
                DbParameter TotalAmountParam = null;
                DbParameter TotalAmountReceivedParam = null;
                DbParameter TotalRecordsParam = null;


                dbContext.LoadStoredProc("dbo.spBattaSelect")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                     .WithSqlParam("StaffKey", model.DriverKey)
                       .WithSqlParam("CustomerKey", model.CustomerKey)
                              .WithSqlParam("SiteKey", model.SiteKey)
                       
                         .WithSqlParam("PageIndex", model.PageIndex)
                         .WithSqlParam("FromDate", (dbParam) =>
                         {
                             dbParam.DbType = System.Data.DbType.String;
                             dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
                         })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
      })
        .WithSqlParam("PageSize", model.PageSize)
         .WithSqlParam("SortBy", model.SortBy)
         .WithSqlParam("TotalRecords", (dbParam) =>
         {
             dbParam.Direction = System.Data.ParameterDirection.Output;
             dbParam.DbType = System.Data.DbType.Int64;
             TotalRecordsParam = dbParam;
         })
      .WithSqlParam("TotalAmount", (dbParam) =>
      {
          dbParam.Direction = System.Data.ParameterDirection.Output;
          dbParam.DbType = System.Data.DbType.Decimal;
          dbParam.Precision = 18;
          dbParam.Scale = 3;
          TotalAmountParam = dbParam;
      }).WithSqlParam("TotalAmountReceived", (dbParam) =>
      {
          dbParam.Direction = System.Data.ParameterDirection.Output;
          dbParam.DbType = System.Data.DbType.Decimal;
          dbParam.Precision = 18;
          dbParam.Scale = 3;
          TotalAmountReceivedParam = dbParam;
      }).ExecuteStoredProc((handler) =>
      {
          lstBatta = handler.ReadToList<TripModel>() as List<TripModel>;
      });
                model.TotalRecords = Convert.ToInt64((TotalRecordsParam.Value ?? 0));
                model.TotalAmount = Convert.ToDecimal((TotalAmountParam.Value ?? 0));
                model.AmountReceived = Convert.ToDecimal((TotalAmountReceivedParam.Value ?? 0));

                return lstBatta;
            }
            catch (Exception)
            {
                return new List<TripModel>();
            }
        }


        [ActionAuthenticationAttribute(MenuCode = MenuConstants.WorkFlowReport, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult WorkFlowReport()
        
        {


            TripModel model = new TripModel();
            model.Customers = selectListService.FillCustomers();
            model.VehicleTypes = selectListService.FillVehicleTypes();
            model.MaterialTypes = selectListService.FillMaterialTypes();
            model.FromDate = new DateTime(DateTimeUTC.Now.Year, DateTimeUTC.Now.Month, 1);
            model.ToDate = DateTimeUTC.Now;
            return View(model);
        }

        [HttpGet]
        public IActionResult GetWorkFlowReport(DateTime? FromDate, DateTime? ToDate, long VehicleTypeKey, int? VehicleKey,long CustomerKey, long SiteKey, long MaterialTypeKey)
        {
            List<dynamic> BattaList = new List<dynamic>();
            TripModel model = new TripModel();
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.VehicleTypeKey = (byte)VehicleTypeKey;
            model.VehicleKey = VehicleKey ?? 0;
            model.CustomerKey = CustomerKey;
            model.SiteKey = SiteKey;
            model.MaterialTypeKey = MaterialTypeKey;
            BattaList = GetWorkFlowSummary(model);
            return Json(BattaList);
        }

        public List<dynamic> GetWorkFlowSummary(TripModel model)
        {
            try
            {

                List<dynamic> lstBatta = new List<dynamic>();

                dbContext.LoadStoredProc("dbo.spWorkFlowReport")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                          .WithSqlParam("VehicleTypeKey", model.VehicleTypeKey)
                    .WithSqlParam("VehicleKey", model.VehicleKey)
                     .WithSqlParam("CustomerKey", model.CustomerKey)
                      .WithSqlParam("SiteKey", model.SiteKey)
                       .WithSqlParam("MaterialTypeKey", model.MaterialTypeKey)
      .WithSqlParam("FromDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
      })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
      }).ExecuteStoredProc((handler) =>
      {
          lstBatta = handler.ReadToDynamicList<dynamic>() as List<dynamic>;
      });

                return lstBatta;
            }
            catch (Exception)
            {
                return new List<dynamic>();
            }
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