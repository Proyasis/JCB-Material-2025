using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.UI.Controllers
{
    public class InvoiceController : BaseController
    {
        private IInvoiceMasterService InvoiceService;

        public ISelectListService selectListService;
        public IHostingEnvironment hostingEnvironment;

        public InvoiceController(IInvoiceMasterService objInvoiceService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification, IHostingEnvironment objHostingEnvironment) : base(objStaffService, objToastNotification)
        {
            this.InvoiceService = objInvoiceService;
            this.selectListService = objSelectListService;
            this.hostingEnvironment = objHostingEnvironment;
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Invoice, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult InvoiceList()
        {
            InvoiceModel model = new InvoiceModel();
            model.Customers = selectListService.FillB2BCustomers();

            var InvoiceURL = string.Format(UrlConstants.CustomInvoiceURL + "Invoice.html", DbConstants.User.CompanyKey);

            string InvoiceFile = System.IO.Path.Combine(hostingEnvironment.ContentRootPath, InvoiceURL);
            InvoiceFile = InvoiceFile.Replace("~", "");
            if (!System.IO.File.Exists(InvoiceFile))
            {
                InvoiceURL = UrlConstants.CommonInvoiceURL + "Invoice.html";
            }

            ViewBag.InvoiceURL = InvoiceURL;
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Invoice, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditInvoice(long? id)
        {
            InvoiceModel model = new InvoiceModel();
            var Invoice = InvoiceService.GetInvoiceById(id ?? 0);
            if (Invoice == null)
            {
                Invoice = new InvoiceModel();

            }
            FillDropdownList(Invoice);
            return PartialView(Invoice);
        }

        [HttpPost]
        public IActionResult AddEditInvoice(InvoiceModel Invoice)
        {

            if (ModelState.IsValid)
            {
                if (Invoice.RowKey == 0)
                {
                    Invoice = InvoiceService.CreateInvoice(Invoice);
                }
                else
                {
                    Invoice = InvoiceService.UpdateInvoice(Invoice);
                }

                if (!Invoice.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Invoice.Message);
                }
                else
                {
                    return Json(Invoice);
                }
                FillDropdownList(Invoice);
                Invoice.Message = "";
                return PartialView(Invoice);
            }
            FillDropdownList(Invoice);
            Invoice.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Invoice);

        }

        public JsonResult GetAllInvoice(String searchText, long? CustomerKey, int page, int rows, string sidx, string sord)
        {
            List<InvoiceModel> InvoiceList = new List<InvoiceModel>();
            InvoiceModel model = new InvoiceModel();
            model.InvoiceNumber = searchText;
            model.CustomerKey = CustomerKey ?? 0;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            InvoiceList = InvoiceService.GetAllInvoice(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = InvoiceList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Invoice, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteInvoice(long id)
        {
            InvoiceModel objViewModel = new InvoiceModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = InvoiceService.DeleteInvoice(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Invoice, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteInvoiceDetail(long id)
        {
            InvoiceModel objViewModel = new InvoiceModel();
            InvoiceDetailModel model = new InvoiceDetailModel();
            model.RowKey = id;
            try
            {
                objViewModel = InvoiceService.DeleteInvoiceDetail(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult GetTripDetailById(long? id)
        {
            return Json(InvoiceService.GetTripDetailById(id ?? 0));
        }
        [HttpGet]
        public JsonResult CheckTripExists(long TripKey)
        {

            return Json(true);
        }
        private void FillDropdownList(InvoiceModel model)
        {
            model.Customers = selectListService.FillB2BCustomers();
            model.Trips = selectListService.FillTripById(model.CustomerKey ?? 0);
            model.InvoiceDate = model.InvoiceDate == null ? DateTimeUTC.Now : model.InvoiceDate;
        }

    }
}