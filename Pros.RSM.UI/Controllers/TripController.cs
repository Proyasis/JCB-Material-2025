using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace Pros.RSM.UI.Controllers
{
    public class TripController : BaseController
    {
        private ITripService tripService;
        private ISelectListService selectListService;
        private ICustomerService customerService;
        private ICustomerAccountService customerAccountService;
        private ISiteService siteService;
        private ISharedService sharedService;
        public IHostingEnvironment hostingEnvironment;
        private readonly IVehicleTypeService vehicleTypeService; 
        private readonly string _connectionString; 
        public TripController(ITripService objTripService,
            ISelectListService objSelectListService,
             ICustomerService objCustomerService,
             ICustomerAccountService objCustomerAccountService,
             ISiteService objSiteService,
             IStaffService objStaffService,
             ISharedService objSharedService,
            IToastNotification objToastNotification, IConfiguration configuration,
            IVehicleTypeService vehicleTypeService,
            IHostingEnvironment objHostingEnvironment) : base(objStaffService, objToastNotification)
        {
            this.tripService = objTripService;
            this.selectListService = objSelectListService;
            this.customerService = objCustomerService;
            this.customerAccountService = objCustomerAccountService;
            this.siteService = objSiteService;
            this.sharedService = objSharedService;
            this.vehicleTypeService = vehicleTypeService;
            _connectionString = configuration.GetConnectionString("RSMConnection");
            this.hostingEnvironment = objHostingEnvironment;

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult TripList(byte? id, long? From, long? To)
        {
            TripModel model = new TripModel();
            model.TripScheduleStatusKey = id ?? DbConstants.TripStatus.Started;

            if (From != null)
            {
                model.FromDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(From ?? 0).ToLocalTime();
            }

            if (To != null)
            {
                model.ToDate = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(To ?? 0).ToLocalTime();
            }
        
            FillDropdowns(model);
            model.Vehicles = selectListService.FillVehicle();
            var StatementURL = string.Format(UrlConstants.CustomInvoiceURL + "Statement.html", DbConstants.User.CompanyKey);

            string StatementFile = System.IO.Path.Combine(hostingEnvironment.ContentRootPath, StatementURL);
            StatementFile = StatementFile.Replace("~", "");
            if (!System.IO.File.Exists(StatementFile))
            {
                StatementURL = UrlConstants.CommonInvoiceURL + "Statement.html";
            }

            ViewBag.StatementURL = StatementURL;
            return View(model);
        }

        [HttpPost]
        public IActionResult TripDetails(TripModel model)
         {


            List<TripModel> TripList = new List<TripModel>();
            TripList = tripService.GetAllTrip(model);
            ViewBag.HasExpense = sharedService.CheckCompanyMenu(MenuConstants.Expense);
            ViewBag.TotalRecords = model.TotalRecords;
            ViewBag.started = model.StartedCount;
            ViewBag.today = model.TodayCount;
            ViewBag.tomorrow = model.TomorrowCount;
            ViewBag.upcoming = model.UpcomingCount;
            ViewBag.pending = model.PendingCount;
            ViewBag.history = model.HistoryCount;
            return PartialView(TripList);
        }
        [HttpGet]
        public IActionResult Test(TripModel model)
        {
            // Use the passed model or create new if null
            var trip = model ?? new TripModel();

         

            FillDropdowns(trip);

            return PartialView("_VehicleMaterialDropdown", trip);
        }


        [HttpGet]
        public IActionResult ReceiptList(long id, long? CustomerKey)
        {
            CustomerReceiptModel model = new CustomerReceiptModel();
            model = tripService.GetTripReceipts(id);
            model.CustomerKey = CustomerKey;
            return PartialView(model);

        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditTrip(long? id)
        {
            var Trip = tripService.GetTripById(id ?? 0);
            if (Trip == null)
            {
                Trip = new TripModel();
            }
            if (Trip.RowKey == 0)
                Trip.IsAllocated = true;
            FillDropdowns(Trip);
            ViewBag.HasExpense = sharedService.CheckCompanyMenu(MenuConstants.Expense);
            return View(Trip);
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditFinishedTrip(long? id)
        {
            var Trip = tripService.GetTripById(id ?? 0);
            if (Trip == null)
            {
                Trip = new TripModel();
            }
            Trip.TripStatusKey = DbConstants.TripStatus.Finished;
            Trip.IsAllocated = false;
            FillDropdowns(Trip);
            ViewBag.HasExpense = sharedService.CheckCompanyMenu(MenuConstants.Expense);
            return View("AddEditTrip", Trip);
        }
        [HttpPost]
        public IActionResult AddEditTrip(TripModel Trip)
        {

            if (ModelState.IsValid)
            {
                if (Trip.RowKey == 0)
                {
                    Trip = tripService.CreateTrip(Trip);
                }
                else
                {
                    Trip = tripService.UpdateTrip(Trip);
                }

                if (!Trip.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Trip.Message);
                }
                else
                {
                    return Json(Trip);
                }

                Trip.Message = "";
                return Json(Trip);
            }
            Trip.ExceptionMessage = string.Join("; ", ModelState.Values
                                        .SelectMany(x => x.Errors)
                                        .Select(x => x.ErrorMessage));
            Trip.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(Trip);

        }
        [HttpGet]
        public IActionResult GetMaterialsByVehicleId(int vehicleId)
        {
            var materialTypes = new List<SelectListModel>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = @"SELECT Id, MaterialTypeName FROM Material
                      WHERE ',' + VehicleIds + ',' LIKE '%,' + @VehicleId + ',%'
                      ANd Active = '1' ORDER BY MaterialTypeName";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VehicleId", vehicleId.ToString());
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            materialTypes.Add(new SelectListModel
                            {
                                RowKey = Convert.ToInt32(reader["Id"]),
                                Text = reader["MaterialTypeName"].ToString()
                            });
                        }
                    }
                }
            }

            return PartialView("_MaterialTypeDropdown", materialTypes); // ✅ Not AddEditTrip
        }
        [HttpGet]
        public IActionResult GetUnitNamesByMaterialId(int vehicleId)
        {
            var unitNames = new List<SelectListModel>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = @"SELECT Id, UnitName 
                      FROM Material
                       WHERE ',' + VehicleIds + ',' LIKE '%,' + @VehicleId + ',%'
                      ORDER BY MaterialTypeName";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VehicleId", vehicleId.ToString());
                    using (var reader = cmd.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            unitNames.Add(new SelectListModel
                            {
                                RowKey = Convert.ToInt32(reader["Id"]),
                                Text = reader["UnitName"].ToString()
                            });
                        }

                    }
                }
            }
            return PartialView("_UnitNameDropdown", unitNames);
        }





        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.View)]
        [HttpGet]
        public IActionResult ViewTrip(long? id)
        {
            var Trip = tripService.GetTripById(id ?? 0);
            if (Trip == null)
            {
                Trip = new TripModel();
            }

            FillDropdowns(Trip);
            return PartialView("AddEditTrip", Trip);
        }


        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult StartTrip(long? id)
        {
            var Trip = tripService.GetTripById(id ?? 0);

            if (Trip == null)
            {
                Trip = new TripModel();
            }
            if (tripService.CheckVehicleStarted(Trip.VehicleKey))
            {
                var response = HttpContext.Response;
                response.Headers.Add("X-NToastNotify-Title", UIResources.Warning);
                response.Headers.Add("X-NToastNotify-Type", ToastType.Warning.ToString());
                response.Headers.Add("X-NToastNotify-Messages", UIResources.VehicleAlreadyStarted);
                return new EmptyResult();
            }
            tripService.GetVehicleDetailById(Trip);
            FillDropdowns(Trip);
            return PartialView(Trip);
        }

        [HttpPost]
        public IActionResult StartTrip(TripModel Trip)
        {

            if (ModelState.IsValid)
            {

                Trip = tripService.StartTrip(Trip);

                if (!Trip.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Trip.Message);
                }
                else
                {
                    return Json(Trip);
                }

                Trip.Message = "";
                return PartialView(Trip);
            }
            using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            {
                var errorList = ModelState.Values.SelectMany(x => x.Errors.Select(y => y.ErrorMessage).FirstOrDefault()).ToList();

                writer.WriteLine(String.Join(",", errorList));
            }
            Trip.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Trip);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult FinishTrip(long? id)
        {
            var Trip = tripService.GetTripById(id ?? 0);
            if (Trip == null)
            {
                Trip = new TripModel();
            }
            FillDropdowns(Trip);
            ViewBag.HasExpense = sharedService.CheckCompanyMenu(MenuConstants.Expense);
            return PartialView(Trip);
        }

        [HttpPost]
        public IActionResult FinishTrip(TripModel Trip)
        {

            if (ModelState.IsValid)
            {

                Trip = tripService.FinishTrip(Trip);

                if (!Trip.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Trip.Message);
                }
                else
                {
                    return Json(Trip);
                }

                Trip.Message = "";
                return PartialView(Trip);
            }
            using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            {
                var errorList = ModelState.Values.SelectMany(x => x.Errors.Select(y => y.ErrorMessage).FirstOrDefault()).ToList();

                writer.WriteLine(String.Join(",", errorList));
            }
            Trip.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Trip);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteTrip(long id)
        {
            TripModel objViewModel = new TripModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = tripService.DeleteTrip(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteOtherCharge(long id)
        {
            TripModel objViewModel = new TripModel();
            TripOtherChargeModel model = new TripOtherChargeModel();
            model.RowKey = id;
            try
            {
                objViewModel = tripService.DeleteOtherCharge(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }


        [HttpGet]
        public IActionResult GetVehicleDetailById(int id, DateTime? TripDate)
        {
            TripModel model = new TripModel();
            model.VehicleKey = id;
            model.TripDate = TripDate;
            tripService.GetVehicleDetailById(model);
            TripModel gstModel = new TripModel();
            gstModel = selectListService.FillGSTDetailsById(model.GSTMasterKey);
            if (gstModel != null)
            {
                model.CGSTPer = gstModel.CGSTPer;
                model.SGSTPer = gstModel.SGSTPer;
                model.IGSTPer = gstModel.IGSTPer;
                model.CessPer = gstModel.CessPer;
            }
            return Ok(model);
        }
        [HttpGet]
        public IActionResult GetGSTDetailsById(long? id)
        {
            TripModel model = selectListService.FillGSTDetailsById(id);
            return Ok(model);
        }

        [HttpGet]
        public IActionResult GetVehicleRentById(TripModel model)
        {
            tripService.GetVehicleRentById(model);
            return Ok(model);
        }

        [HttpGet]
        public JsonResult CheckMobileNumberExists(string CustomerPhone, long CustomerKey)
        {
            CustomerModel model = new CustomerModel();
            model.RowKey = CustomerKey;
            model.MobileNumber = CustomerPhone;
            model = customerService.CheckMobileNumberExists(model);
            return Json(model.IsSuccessful);
        }
        [HttpGet]
        public JsonResult CheckSiteNameExists(string SiteName, long SiteKey, long CustomerKey)
        {
            SiteModel model = new SiteModel();
            model.RowKey = SiteKey;
            model.SiteName = SiteName;
            model.CustomerKey = CustomerKey;
            model = siteService.CheckSiteNameExists(model);
            return Json(model.IsSuccessful);
        }

        [HttpGet]
        public JsonResult CheckOtherChargeExists(int OtherChargeKey)
        {

            return Json(true);
        }

        [HttpGet]
        public IActionResult AddEditCustomerReceipt(long? id, long? CustomerKey, long? TripKey, decimal? DueAmount)
        {
            var cusReceipt = customerAccountService.GetCustomerReceiptById(id ?? 0, CustomerKey);
            if (cusReceipt.DueAmount == null)
                cusReceipt.DueAmount = DueAmount;
            cusReceipt.TripKey = TripKey;
            return PartialView("~/Views/CustomerAccount/AddEditCustomerReceipt.cshtml", cusReceipt);
        }

        [HttpGet]
        public JsonResult CheckMeterStartExists(decimal? MeterStart, long RowKey, int VehicleKey)
        {
            if ((MeterStart ?? 0) == 0)
            {
                return Json(true);
            }
            TripModel model = new TripModel();
            model.RowKey = RowKey;
            model.VehicleKey = VehicleKey;
            model.MeterStart = MeterStart ?? 0;
            model = tripService.CheckMeterStartExists(model);
            return Json(model.IsSuccessful);
        }

        [HttpGet]
        public JsonResult CheckMeterEndExists(decimal? MeterEnd, long RowKey, int VehicleKey)
        {
            if ((MeterEnd ?? 0) == 0)
            {
                return Json(true);
            }
            TripModel model = new TripModel();
            model.RowKey = RowKey;
            model.VehicleKey = VehicleKey;
            model.MeterEnd = MeterEnd ?? 0;
            model = tripService.CheckMeterEndExists(model);
            return Json(model.IsSuccessful);
        }

        private void FillDropdowns(TripModel model)
        {
            model.CustomerTypes = selectListService.FillCustomerTypes();

            model.Customers = selectListService.FillCustomers();
            model.Sites = selectListService.FillSiteById(model.CustomerKey ?? 0);
            model.VehicleTypes = selectListService.FillVehicleTypes();
            //model.VehicleSubTypes = selectListService.FillVehicleSubTypeById(model.VehicleTypeKey);
            model.Vehicles = selectListService.FillVehicleById(model.VehicleTypeKey);
            model.Drivers = selectListService.FillDrivers();
            model.Cleaners = selectListService.FillCleaners();
            model.TripStatuses = selectListService.FillTripStatus(model.TripStatusKey);
            model.RentTypes = selectListService.FillRentTypes();
            model.BattaTypes = selectListService.FillBattaTypes();
            model.OtherChargeTypes = selectListService.FillOtherCharges();
            model.States = selectListService.FillStates();
            model.TaxRateTypes = selectListService.FillTaxRateTypes();
            model.GSTMasters = selectListService.FillGSTMasters();
            if (model.CustomerOldBalance == null && model.CustomerKey != null)
            {
                model.CustomerOldBalance = selectListService.FillCustomerBalanceById(model.CustomerKey ?? 0);
            }
            TripModel tripModel = selectListService.FillGSTDetails();
            if (tripModel != null)
            {
                model.CGSTPer = model.CGSTPer == null ? tripModel.CGSTPer : model.CGSTPer;
                model.SGSTPer = model.SGSTPer == null ? tripModel.SGSTPer : model.SGSTPer;
                model.IGSTPer = model.IGSTPer == null ? tripModel.IGSTPer : model.IGSTPer;
                model.CessPer = model.CessPer == null ? tripModel.CessPer : model.CessPer;
            }
            List<SelectListModel> ExpenseTypes = selectListService.FillExpenseTypes();
            List<SelectListModel> SpentByStaffs = selectListService.FillStaffs().Where(row => row.RowKey == model.DriverKey || row.RowKey == model.CleanerKey).ToList();
            foreach (ExpenseModel expense in model.TripExpenses)
            {
                expense.ExpenseTypes = ExpenseTypes;
                expense.SpentByStaffs = SpentByStaffs;
            }
            if (model.MeterStart == 0)
                tripService.GetVehicleDetailById(model);

        }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class TripApiController : BaseApiController
    {
        private ITripService tripService;
        private ISelectListService selectListService;
        public TripApiController(ITripService objTripService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.tripService = objTripService;
            this.selectListService = objSelectListService;
        }

        [HttpGet("AddEditTrip")]
        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.AddEdit)]
        public ActionResult<TripModel> AddEditTrip(long? id)
        {
            var Trip = tripService.GetTripById(id ?? 0);
            if (Trip == null)
            {
                Trip = new TripModel();
            }
            FillDropdowns(Trip);
            return Trip;
        }


        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditTrip")]
        public ActionResult<TripModel> AddEditTrip(TripModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = tripService.CreateTrip(model);
                }
                else
                {
                    model = tripService.UpdateTrip(model);
                }

                if (model.Message != AppConstants.Common.SUCCESS)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                //else
                //{
                //    return Json(model);
                //}

                return model;
            }
            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return model;
        }

        [HttpPost("StartTrip")]
        public ActionResult<TripModel> StartTrip(TripModel Trip)
        {

            if (ModelState.IsValid)
            {

                Trip = tripService.StartTrip(Trip);

                if (!Trip.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Trip.Message);
                }
                else
                {
                    return Trip;
                }

                Trip.Message = "";
                return Trip;
            }

            Trip.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Trip;

        }

        [HttpPost("FinishTrip")]
        public ActionResult<TripModel> FinishTrip(TripModel Trip)
        {

            if (ModelState.IsValid)
            {

                Trip = tripService.FinishTrip(Trip);

                if (!Trip.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Trip.Message);
                }
                else
                {
                    return Trip;
                }

                Trip.Message = "";
                return Trip;
            }
            Trip.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Trip;

        }
        [HttpGet("FillSearchDropdown")]
        public ActionResult<TripModel> FillSearchDropdown()
        {
            TripModel model = new TripModel();
            model.TripStatusKey = DbConstants.TripStatus.Started;
            FillDropdowns(model);
            model.Vehicles = selectListService.FillVehicle();
            return model;
        }
        //[ValidateAntiForgeryToken]
        [HttpGet("GetAllTrip")]
        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.MenuAccess)]
        public JsonResult GetAllTrip(string CustomerName, int? VehicleKey, int? DriverKey, int? CleanerKey, byte? TripScheduleStatusKey, DateTime? FromDate, DateTime? ToDate, int PageIndex, int PageSize)
        {
            TripModel model = new TripModel();
            model.CustomerName = CustomerName;
            model.VehicleKey = VehicleKey ?? 0;
            model.DriverKey = DriverKey ?? 0;
            model.CleanerKey = CleanerKey;
            model.TripScheduleStatusKey = TripScheduleStatusKey ?? 0;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = PageIndex;
            model.PageSize = PageSize;

            List<TripModel> TripList = new List<TripModel>();
            TripList = tripService.GetAllTrip(model);

            return new JsonResult(new
            {
                results = TripList,
                model.TotalRecords,
                model.StartedCount,
                model.TodayCount,
                model.TomorrowCount,
                model.UpcomingCount,
                model.PendingCount,
                model.HistoryCount,
            });
        }
        [HttpGet("GetVehicleDetailById")]
        public ActionResult<TripModel> GetVehicleDetailById(int id)
        {
            TripModel model = new TripModel();
            model.VehicleKey = id;
            tripService.GetVehicleDetailById(model);
            return model;
        }


        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Trip, ActionCode = ActionConstants.Delete)]
        [HttpDelete("{id}")]
        public ActionResult<TripModel> DeleteTrip(long id)
        {
            TripModel model = new TripModel();

            model.RowKey = id;
            try
            {
                model = tripService.DeleteTrip(model);
            }
            catch (Exception)
            {
                model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return model;
        }

        private void FillDropdowns(TripModel model)
        {
            model.CustomerTypes = selectListService.FillCustomerTypes();
            model.Customers = selectListService.FillCustomers();
            model.Sites = selectListService.FillSiteById(model.CustomerKey ?? 0);
            model.VehicleTypes = selectListService.FillVehicleTypes();
            //model.VehicleSubTypes = selectListService.FillVehicleSubTypeById(model.VehicleTypeKey);
            model.Vehicles = selectListService.FillVehicleById(model.VehicleTypeKey);
            model.Drivers = selectListService.FillDrivers();
            model.Cleaners = selectListService.FillCleaners();
            model.TripStatuses = selectListService.FillTripStatus(model.TripStatusKey);
            model.RentTypes = selectListService.FillRentTypes();
            model.OtherChargeTypes = selectListService.FillOtherCharges();
            model.States = selectListService.FillStates();
            model.TaxRateTypes = selectListService.FillTaxRateTypes();
            if (model.CustomerOldBalance == null && model.CustomerKey != null)
            {
                model.CustomerOldBalance = selectListService.FillCustomerBalanceById(model.CustomerKey ?? 0);
            }
            TripModel tripModel = selectListService.FillGSTDetails();
            if (tripModel != null)
            {
                model.CGSTPer = model.CGSTPer == null ? tripModel.CGSTPer : model.CGSTPer;
                model.SGSTPer = model.SGSTPer == null ? tripModel.SGSTPer : model.SGSTPer;
                model.IGSTPer = model.IGSTPer == null ? tripModel.IGSTPer : model.IGSTPer;
                model.CessPer = model.CessPer == null ? tripModel.CessPer : model.CessPer;
            }
            List<SelectListModel> ExpenseTypes = selectListService.FillExpenseTypes();
            List<SelectListModel> SpentByStaffs = selectListService.FillStaffs().Where(row => row.RowKey == model.DriverKey || row.RowKey == model.CleanerKey).ToList();
            foreach (ExpenseModel expense in model.TripExpenses)
            {
                expense.ExpenseTypes = ExpenseTypes;
                expense.SpentByStaffs = SpentByStaffs;
                expense.HideStaffKey = new short[] { DbConstants.Designation.Driver, DbConstants.Designation.Operator, DbConstants.Designation.Cleaner }.Contains(DbConstants.User.DesignationKey) ? DbConstants.User.StaffKey : null;

            }

        }
    }
}