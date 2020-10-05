using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Pros.RSM.UI.Controllers
{
    public class SupplierController : BaseController
    {
        private ISupplierService SupplierService;

        public ISelectListService selectListService;


        public SupplierController(ISupplierService objSupplierService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.SupplierService = objSupplierService;
            this.selectListService = objSelectListService;
        }

        [HttpGet]
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Supplier, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult SupplierList()
        {
            SupplierModel model = new SupplierModel();

            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Supplier, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditSupplier(long? id)
        {
            SupplierModel model = new SupplierModel();
            var Supplier = SupplierService.GetSupplierById(id ?? 0);
            if (Supplier == null)
            {
                Supplier = new SupplierModel();
            }
            Supplier.States = selectListService.FillStates();
            return PartialView(Supplier);
        }

        [HttpPost]
        public IActionResult AddEditSupplier(SupplierModel Supplier)
        {

            if (ModelState.IsValid)
            {
                if (Supplier.RowKey == 0)
                {
                    Supplier = SupplierService.CreateSupplier(Supplier);
                }
                else
                {
                    Supplier = SupplierService.UpdateSupplier(Supplier);
                }

                if (!Supplier.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Supplier.Message);
                }
                else
                {
                    Supplier.States = selectListService.FillStates();
                    return Json(Supplier);
                }

                Supplier.Message = "";
                Supplier.States = selectListService.FillStates();
                return PartialView(Supplier);
            }

            Supplier.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            Supplier.States = selectListService.FillStates();
            return PartialView(Supplier);

        }

        public JsonResult GetAllSupplier(String searchText, int page, int rows, string sidx, string sord)
        {
            List<SupplierModel> SupplierList = new List<SupplierModel>();
            SupplierModel model = new SupplierModel();
            model.SupplierName = searchText;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            SupplierList = SupplierService.GetAllSupplier(model);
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

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Supplier, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteSupplier(long id)
        {
            SupplierModel objViewModel = new SupplierModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = SupplierService.DeleteSupplier(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [HttpGet]
        public JsonResult CheckMobileNumberExists(string MobileNumber, long RowKey)
        {
            SupplierModel model = new SupplierModel();
            model.RowKey = RowKey;
            model.MobileNumber = MobileNumber;
            model = SupplierService.CheckMobileNumberExists(model);
            return Json(model.IsSuccessful);
        }

    }
}