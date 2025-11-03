using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

using System.IO;
using Pros.RSM.Data.DBContext;
using Pros.RSM.Business.Extensions;
using System.Data.Common;
using System.Linq;

namespace Pros.RSM.UI.Controllers
{
    public class CustomerAccountController : BaseController
    {

        private ICustomerAccountService CustomerAccountService;
        public ICustomerService customerService;
        public ICompanyService companyService;
        public ISelectListService selectListService;
        private RSMContext dbContext;
        public IHostingEnvironment hostingEnvironment;


        public CustomerAccountController(
            ICustomerAccountService objCustomerAccountService,
            ICustomerService objCustomerService,
           ICompanyService objCompanyService,
            ISelectListService objSelectListService,
            IStaffService objStaffService,
            IToastNotification objToastNotification,
            IVehicleService objVehicleService, RSMContext dbContext, //PN Added for Vehicle Filter
            IHostingEnvironment objHostingEnvironment) : base(objStaffService, objToastNotification)
        {
            this.CustomerAccountService = objCustomerAccountService;
            this.customerService = objCustomerService;
            this.companyService = objCompanyService;
            this.selectListService = objSelectListService;
            this.dbContext = dbContext;
            this.hostingEnvironment = objHostingEnvironment;
        }


        [HttpGet]
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.CustomerAccount, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult CustomerAccountList()
        {
            CustomerModel model = new CustomerModel();
            model.CustomerTypes = selectListService.FillCustomerTypes();
            return View(model);
        }
        [HttpPost]
        public JsonResult GetAllCustomerAccounts(String searchText, DateTime? FromDate, DateTime? ToDate, bool? IsBalanceDue, int page, int rows, string sidx, string sord)
        {
            List<CustomerModel> CustomerList = new List<CustomerModel>();
            CustomerModel model = new CustomerModel();
            model.CustomerName = searchText;
            model.isBalanceDue = IsBalanceDue ?? false;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            CustomerList = CustomerAccountService.GetAllCustomerAccount(model);
            var totalPage = (int)Math.Ceiling(model.TotalRecords / (float)rows);
            var jsonData = new
            {
                total = totalPage,
                page,
                records = model.TotalRecords,
                rows = CustomerList
            };
            return Json(jsonData);
        }

       // [HttpPost]



        [HttpGet]
        public JsonResult GetAllCustomerReceipts(long CustomerKey, DateTime? FromDate, DateTime? ToDate, int page, int rows, string sidx, string sord)
        {
            List<CustomerPaymentModel> receiptList = new List<CustomerPaymentModel>();
            CustomerModel model = new CustomerModel();
            model.RowKey = CustomerKey;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            receiptList = CustomerAccountService.GetAllCustomerReceipt(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = receiptList
            };
            return Json(jsonData);
        }
        [HttpGet]
        public JsonResult GetAllCustomerPayments(long CustomerKey, DateTime? FromDate, DateTime? ToDate, int page, int rows, string sidx, string sord)
        {
            List<CustomerPaymentModel> paymentList = new List<CustomerPaymentModel>();
            CustomerModel model = new CustomerModel();
            model.RowKey = CustomerKey;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            paymentList = CustomerAccountService.GetAllCustomerPayment(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = paymentList
            };
            return Json(jsonData);
        }


        [HttpPost]
        public IActionResult CustomerAccountDetails(CustomerModel model)
        {
            var paymentList = CustomerAccountService.GetCustomerAccountById(model, null);
            ViewBag.OpeningBalance = model.OpeningBalance;
            ViewBag.ClosingBalance = model.ClosingBalance;
            return PartialView(paymentList);
        }



        [HttpPost]
        public IActionResult CustomerAccountStatement(CustomerModel model, long? TripKey)
        {
            var paymentList = CustomerAccountService.GetCustomerAccountById(model, TripKey);
            ViewBag.OpeningBalance = model.OpeningBalance;
            ViewBag.ClosingBalance = model.ClosingBalance;
            CompanyModel Company = companyService.GetCompanyById(DbConstants.User.CompanyKey);
            Company.CompanyLogo = Company.CompanyLogo;
            CustomerModel Customer = new CustomerModel();
            if (model.RowKey != 0)
            {
                Customer = customerService.GetCustomerById(model.RowKey);
            }
            else
            {
                Customer = selectListService.FillWalkinCustomerDetailById(TripKey ?? 0);
            }
            var json = new
            {
                model.OpeningBalance,
                model.ClosingBalance,
                CustomerStatements = paymentList,
                Company,
                Customer
            };
            return Json(json);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.CustomerAccount, ActionCode = ActionConstants.View)]
        [HttpGet]
        public IActionResult ViewCustomerAccount(long? id)
        {
            CustomerModel model = new CustomerModel();

            model = GetCustomerDetailById(id);
            model.ToDate = DateTimeUTC.Now;
            model.Vehicles = selectListService.FillVehicle(); //PN Added for Vehicle Filter in Customer Account –> Viewbu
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
        public CustomerModel GetCustomerDetailById(long? id)
        {
            try
            {
                CustomerModel Customer = new CustomerModel();

                dbContext.LoadStoredProc("dbo.spCustomerSelect")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                    .WithSqlParam("CustomerKey", id)
                    .ExecuteStoredProc((handler) =>
                    {
                        Customer = handler.ReadToList<CustomerModel>().FirstOrDefault() as CustomerModel;
                    });

                if (Customer == null)
                    Customer = new CustomerModel { RowKey = id ?? 0 };

                Customer.Sites = dbContext.Site
        .Where(s => s.CustomerKey == id)
        .OrderBy(s => s.SiteName)
        .Select(s => new SelectListModel
        {
            RowKey = s.RowKey,
            Text = s.SiteName
        })
        .ToList();

                return Customer;
            }
            catch (Exception)
            {
                return new CustomerModel { RowKey = id ?? 0 };
            }
        }

        
    [ActionAuthenticationAttribute(MenuCode = MenuConstants.CustomerAccount, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditCustomerReceipt(long? id, long CustomerKey, decimal? DueAmount)
        {
            var cusReceipt = CustomerAccountService.GetCustomerReceiptById(id ?? 0, CustomerKey);
            if (cusReceipt.DueAmount == null)
                cusReceipt.DueAmount = DueAmount;

            return PartialView(cusReceipt);
        }

        [HttpPost]
        public IActionResult AddEditCustomerReceipt(CustomerReceiptModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = CustomerAccountService.CreateCustomerReceipt(model);
                }
                else
                {
                    model = CustomerAccountService.UpdateCustomerReceipt(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }

                model.Message = "";
                return Json(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(model);

        }

        [HttpGet]
        public IActionResult CustomerReceiptDetails(long? RowKey, long? CustomerKey, long? TripKey, DateTime? ReceiptDate, bool? IsDeductionAutomatic)
        {
            CustomerReceiptModel cusReceipt = new CustomerReceiptModel();
            cusReceipt.RowKey = RowKey ?? 0;
            cusReceipt.CustomerKey = CustomerKey;
            cusReceipt.ReceiptDate = ReceiptDate;
            cusReceipt.TripKey = TripKey;
            CustomerAccountService.FillTripReceipts(cusReceipt);
            CustomerAccountService.FillAdvances(cusReceipt);
            cusReceipt.IsDeductionAutomatic = IsDeductionAutomatic ?? false;
            return PartialView(cusReceipt);

        }


        [ActionAuthenticationAttribute(MenuCode = MenuConstants.CustomerAccount, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteCustomerReceipt(long id)
        {
            CustomerReceiptModel objViewModel = new CustomerReceiptModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = CustomerAccountService.DeleteCustomerReceipt(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.CustomerAccount, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditCustomerPayment(long? id, long CustomerKey)
        {
            var cusPayment = CustomerAccountService.GetCustomerPaymentById(id ?? 0, CustomerKey);

            return PartialView(cusPayment);
        }

        [HttpPost]
        public IActionResult AddEditCustomerPayment(CustomerPaymentModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = CustomerAccountService.CreateCustomerPayment(model);
                }
                else
                {
                    model = CustomerAccountService.UpdateCustomerPayment(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }

                model.Message = "";
                return Json(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(model);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.CustomerAccount, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteCustomerPayment(long id)
        {
            CustomerPaymentModel objViewModel = new CustomerPaymentModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = CustomerAccountService.DeleteCustomerPayment(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
    }
}