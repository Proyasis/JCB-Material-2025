using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Pros.RSM.UI.Controllers
{
    public class SupplierAccountController : BaseController
    {
        private ISupplierAccountService SupplierAccountService;
        public ISupplierService SupplierService;
        public ICompanyService companyService;
        public ISelectListService selectListService;

        public IHostingEnvironment hostingEnvironment;


        public SupplierAccountController(
            ISupplierAccountService objSupplierAccountService,
            ISupplierService objSupplierService,
           ICompanyService objCompanyService,
            ISelectListService objSelectListService,
            IStaffService objStaffService,
            IToastNotification objToastNotification,
            IHostingEnvironment objHostingEnvironment) : base(objStaffService, objToastNotification)
        {
            this.SupplierAccountService = objSupplierAccountService;
            this.SupplierService = objSupplierService;
            this.companyService = objCompanyService;
            this.selectListService = objSelectListService;
            this.hostingEnvironment = objHostingEnvironment;
        }


        [HttpGet]
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.SupplierAccount, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult SupplierAccountList(bool? due)
        {
            
            SupplierModel model = new SupplierModel();
            model.isBalanceDue = due ?? false;
            return View(model);
        }
        [HttpPost]
        public JsonResult GetAllSupplierAccounts(String searchText, DateTime? FromDate, DateTime? ToDate, bool? IsBalanceDue, int page, int rows, string sidx, string sord)
        {
            List<SupplierModel> SupplierList = new List<SupplierModel>();
            SupplierModel model = new SupplierModel();
            model.SupplierName = searchText;
            model.isBalanceDue = IsBalanceDue ?? false;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            SupplierList = SupplierAccountService.GetAllSupplierAccount(model);
            var totalPage = (int)Math.Ceiling(model.TotalRecords / (float)rows);
            var jsonData = new
            {
                total = totalPage,
                page,
                records = model.TotalRecords,
                rows = SupplierList
            };
            return Json(jsonData);
        }

        [HttpPost]



        [HttpGet]
        public JsonResult GetAllSupplierPayments(long SupplierKey, DateTime? FromDate, DateTime? ToDate, int page, int rows, string sidx, string sord)
        {
            List<SupplierPaymentModel> PaymentList = new List<SupplierPaymentModel>();
            SupplierModel model = new SupplierModel();
            model.RowKey = SupplierKey;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            PaymentList = SupplierAccountService.GetAllSupplierPayment(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = PaymentList
            };
            return Json(jsonData);
        }


        [HttpPost]
        public IActionResult SupplierAccountDetails(SupplierModel model)
        {
            var paymentList = SupplierAccountService.GetSupplierAccountById(model);
            ViewBag.OpeningBalance = model.OpeningBalance;
            ViewBag.ClosingBalance = model.ClosingBalance;
            return PartialView(paymentList);
        }



        [HttpPost]
        public IActionResult SupplierAccountStatement(SupplierModel model)
        {
            var paymentList = SupplierAccountService.GetSupplierAccountById(model);
            ViewBag.OpeningBalance = model.OpeningBalance;
            ViewBag.ClosingBalance = model.ClosingBalance;
            CompanyModel Company = companyService.GetCompanyById(DbConstants.User.CompanyKey);
            Company.CompanyLogo = Company.CompanyLogo;
            SupplierModel Supplier = SupplierService.GetSupplierById(model.RowKey);
            var json = new
            {
                model.OpeningBalance,
                model.ClosingBalance,
                SupplierStatements = paymentList,
                Company,
                Supplier
            };
            return Json(json);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.SupplierAccount, ActionCode = ActionConstants.View)]
        [HttpGet]
        public IActionResult ViewSupplierAccount(long? id)
        {
            SupplierModel model = new SupplierModel();

            model = SupplierAccountService.GetSupplierDetailById(id);
            model.ToDate = DateTimeUTC.Now;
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

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.SupplierAccount, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditSupplierPayment(long? id, long? SupplierKey, decimal? DueAmount)
        {
            var supPayment = SupplierAccountService.GetSupplierPaymentById(id ?? 0, SupplierKey);
            if (supPayment.DueAmount == null)
                supPayment.DueAmount = DueAmount;
            FillDropdownList(supPayment);
            return PartialView(supPayment);
        }

        [HttpPost]
        public IActionResult AddEditSupplierPayment(SupplierPaymentModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = SupplierAccountService.CreateSupplierPayment(model);
                }
                else
                {
                    model = SupplierAccountService.UpdateSupplierPayment(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    FillDropdownList(model);
                    return Json(model);
                }

                FillDropdownList(model);
                return Json(model);
            }
            FillDropdownList(model);
            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(model);

        }

        [HttpGet]
        public IActionResult SupplierPaymentDetails(long? RowKey, long? SupplierKey, long? PurchaseInvoiceKey, DateTime? PaymentDate, bool? IsDeductionAutomatic)
        {
            SupplierPaymentModel supPayment = new SupplierPaymentModel();
            supPayment.RowKey = RowKey ?? 0;
            supPayment.SupplierKey = SupplierKey;
            supPayment.PaymentDate = PaymentDate;
            supPayment.PurchaseInvoiceKey = PurchaseInvoiceKey;
            SupplierAccountService.FillInvoicePayments(supPayment);
            if (supPayment.PurchaseInvoiceKey == null)
                SupplierAccountService.FillAdvances(supPayment);
            supPayment.IsDeductionAutomatic = IsDeductionAutomatic ?? false;
            return PartialView(supPayment);

        }


        [ActionAuthenticationAttribute(MenuCode = MenuConstants.SupplierAccount, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteSupplierPayment(long id)
        {
            SupplierPaymentModel objViewModel = new SupplierPaymentModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = SupplierAccountService.DeleteSupplierPayment(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        private void FillDropdownList(SupplierPaymentModel model)
        {

            model.Staffs = selectListService.FillStaffs();
        }

    }
}