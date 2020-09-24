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
    public class DailyCollectionController : BaseController
    {
        private IDailyCollectionService InvoiceService;

        public ISelectListService selectListService;
        public IHostingEnvironment hostingEnvironment;

        public DailyCollectionController(IDailyCollectionService objInvoiceService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification, IHostingEnvironment objHostingEnvironment) : base(objStaffService, objToastNotification)
        {
            this.InvoiceService = objInvoiceService;
            this.selectListService = objSelectListService;
            this.hostingEnvironment = objHostingEnvironment;
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.DailyCollection, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult DailyCollectionList()
        {
            DailyCollectionModel model = new DailyCollectionModel();
            FillDropdownList(model);
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.DailyCollection, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditDailyCollection(long? id, int? StaffKey, long? CustomerKey)
        {
            DailyCollectionModel model = new DailyCollectionModel();
            model.RowKey = id ?? 0;
            model.StaffKey = StaffKey ?? 0;
            model.CustomerKey = CustomerKey;
            var Invoice = InvoiceService.GetDailyCollectionById(model);
            if (Invoice == null)
            {
                Invoice = new DailyCollectionModel();

            }
            FillDropdownList(Invoice);
            return PartialView(Invoice);
        }

        [HttpPost]
        public IActionResult AddEditDailyCollection(DailyCollectionModel Invoice)
        {

            if (ModelState.IsValid)
            {
                if (Invoice.RowKey == 0)
                {
                    Invoice = InvoiceService.CreateDailyCollection(Invoice);
                }
                else
                {
                    Invoice = InvoiceService.UpdateDailyCollection(Invoice);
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

        public JsonResult GetAllDailyCollection(byte Type, int? StaffKey, long? CustomerKey, int? page, int? rows, string sidx, string sord)
        {

            List<DailyCollectionModel> InvoiceList = new List<DailyCollectionModel>();
            DailyCollectionModel model = new DailyCollectionModel();

            model.CustomerKey = CustomerKey ?? 0;
            model.StaffKey = StaffKey ?? 0;
            model.Type = Type;
            model.PageIndex = page ?? 0;
            model.PageSize = rows ?? 0;
            model.SortBy = sidx;
            model.SortOrder = sord;
            InvoiceList = InvoiceService.GetAllDailyCollection(model);
            int pageIndex = Convert.ToInt32(page ?? 1) - 1;
            int pageSize = rows ?? 10;
            long toatalRecords = page == null ? InvoiceList.Count() : model.TotalRecords;
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)(rows ?? 10));

            var jsonData = new
            {
                total = totalPage,
                page = page ?? 1,
                records = toatalRecords,
                rows = InvoiceList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.DailyCollection, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteDailyCollection(long id)
        {
            DailyCollectionModel objViewModel = new DailyCollectionModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = InvoiceService.DeleteDailyCollection(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.DailyCollection, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteInvoiceDetail(long id)
        {
            DailyCollectionModel objViewModel = new DailyCollectionModel();
            DailyCollectionDetailModel model = new DailyCollectionDetailModel();
            model.RowKey = id;
            try
            {
                objViewModel = InvoiceService.DeleteDailyCollectionDetail(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        private void FillDropdownList(DailyCollectionModel model)
        {
            model.Staffs = selectListService.FillStaffs();
            model.Customers = selectListService.FillCustomers();
        }
    }
}