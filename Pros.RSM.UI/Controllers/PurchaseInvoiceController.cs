using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Pros.RSM.UI.Controllers
{
    public class PurchaseInvoiceController : BaseController
    {
        private IPurchaseInvoiceService PurchaseInvoiceService;
        private ISupplierAccountService supplierAccountService;
        public ISelectListService selectListService;

        public PurchaseInvoiceController(IPurchaseInvoiceService objPurchaseInvoiceService, ISupplierAccountService objSupplierAccountService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.PurchaseInvoiceService = objPurchaseInvoiceService;
            this.supplierAccountService = objSupplierAccountService;
            this.selectListService = objSelectListService;
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.PurchaseInvoice, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult PurchaseInvoiceList()
        {
            PurchaseInvoiceModel model = new PurchaseInvoiceModel();
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.PurchaseInvoice, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditPurchaseInvoice(long? id)
        {
            PurchaseInvoiceModel model = new PurchaseInvoiceModel();
            var PurchaseInvoice = PurchaseInvoiceService.GetPurchaseInvoiceById(id ?? 0);
            if (PurchaseInvoice == null)
            {
                PurchaseInvoice = new PurchaseInvoiceModel();

            }
            FillDropdownList(PurchaseInvoice);
            return View(PurchaseInvoice);
        }

        [HttpPost]
        public IActionResult AddEditPurchaseInvoice(PurchaseInvoiceModel PurchaseInvoice)
        {

            if (ModelState.IsValid)
            {
                if (PurchaseInvoice.RowKey == 0)
                {
                    PurchaseInvoice = PurchaseInvoiceService.CreatePurchaseInvoice(PurchaseInvoice);
                }
                else
                {
                    PurchaseInvoice = PurchaseInvoiceService.UpdatePurchaseInvoice(PurchaseInvoice);
                }

                if (!PurchaseInvoice.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", PurchaseInvoice.Message);
                }
                else
                {
                    return Json(PurchaseInvoice);
                }
                FillDropdownList(PurchaseInvoice);
                PurchaseInvoice.Message = "";
                return View(PurchaseInvoice);
            }
            FillDropdownList(PurchaseInvoice);
            PurchaseInvoice.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return View(PurchaseInvoice);

        }

        public JsonResult GetAllPurchaseInvoice(String searchText, int page, int rows, string sidx, string sord)
        {
            List<PurchaseInvoiceModel> PurchaseInvoiceList = new List<PurchaseInvoiceModel>();
            PurchaseInvoiceModel model = new PurchaseInvoiceModel();
            model.InvoiceNumber = searchText;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            PurchaseInvoiceList = PurchaseInvoiceService.GetAllPurchaseInvoice(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = PurchaseInvoiceList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.PurchaseInvoice, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeletePurchaseInvoice(long id)
        {
            PurchaseInvoiceModel objViewModel = new PurchaseInvoiceModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = PurchaseInvoiceService.DeletePurchaseInvoice(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.PurchaseInvoice, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeletePurchaseInvoiceDetail(long id)
        {
            PurchaseInvoiceModel objViewModel = new PurchaseInvoiceModel();
            PurchaseInvoiceDetailModel model = new PurchaseInvoiceDetailModel();
            model.RowKey = id;
            try
            {
                objViewModel = PurchaseInvoiceService.DeletePurchaseInvoiceDetail(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [HttpGet]
        public JsonResult GetExpenseTypeDetailById(int? id)
        {
            return Json(PurchaseInvoiceService.GetExpenseTypeDetailById(id ?? 0));
        }

        [HttpGet]
        public IActionResult AddEditSupplierPayment(long? id, long? SupplierKey, long? PurchaseInvoiceKey, decimal? DueAmount)
        {
            var supPayment = supplierAccountService.GetSupplierPaymentById(id ?? 0, SupplierKey);
            if (supPayment.DueAmount == null)
                supPayment.DueAmount = DueAmount;
            supPayment.PurchaseInvoiceKey = PurchaseInvoiceKey;
            FillDropdownList(supPayment);
            return PartialView("~/Views/SupplierAccount/AddEditSupplierPayment.cshtml", supPayment);
        }
        [HttpGet]
        public IActionResult PaymentList(long id, long? SupplierKey)
        {
            SupplierPaymentModel model = new SupplierPaymentModel();
            model = PurchaseInvoiceService.GetInvoicePayments(id);
            model.SupplierKey = SupplierKey;

            return PartialView(model);

        }
        private void FillDropdownList(PurchaseInvoiceModel model)
        {
            model.SupplierTypes = selectListService.FillCustomerTypes();
            model.Suppliers = selectListService.FillSuppliers();
            model.ExpenseTypes = selectListService.FillExpenseTypes();
            model.States = selectListService.FillStates();
            model.UnitOfMeasures = selectListService.FillUnitOfMeasures();
            model.TaxRateTypes = selectListService.FillTaxRateTypes();
            model.Staffs = selectListService.FillStaffs();
            model.Vehicles = selectListService.FillVehicle();
        }
        private void FillDropdownList(SupplierPaymentModel model)
        {

            model.Staffs = selectListService.FillStaffs();
        }
    }
}