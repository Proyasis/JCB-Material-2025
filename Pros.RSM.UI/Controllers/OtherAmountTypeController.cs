using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.UI.Controllers
{
    public class OtherAmountTypeController : BaseController
    {
        private IOtherAmountTypeService OtherAmountTypeService;
        public OtherAmountTypeController(IOtherAmountTypeService objOtherAmountTypeService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.OtherAmountTypeService = objOtherAmountTypeService;
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.OtherAmountType, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult OtherAmountTypeList()
        {
            return View();
        }
       
        [HttpGet]
        public IActionResult GetOtherAmountType(string searchText)
        {
            int page = 1, rows = 10;

            List<OtherAmountTypeModel> OtherAmountTypeList = new List<OtherAmountTypeModel>();
            OtherAmountTypeList = OtherAmountTypeService.GetAllOtherAmountType(searchText);

            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int totalRecords = OtherAmountTypeList.Count();
            var totalPages = (int)Math.Ceiling((float)totalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPages,
                page,
                records = totalRecords,
                rows = OtherAmountTypeList
            };
            return Ok(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.OtherAmountType, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditOtherAmountType(int? id)
        {
            var OtherAmountType = OtherAmountTypeService.GetOtherAmountTypeById(id ?? 0);
            if (OtherAmountType == null)
            {
                OtherAmountType = new OtherAmountTypeModel();
            }
            return PartialView(OtherAmountType);
        }

        [HttpPost]
        public IActionResult AddEditOtherAmountType(OtherAmountTypeModel OtherAmountType)
        {

            if (ModelState.IsValid)
            {
                if (OtherAmountType.RowKey == 0)
                {
                    OtherAmountType = OtherAmountTypeService.CreateOtherAmountType(OtherAmountType);
                }
                else
                {
                    OtherAmountType = OtherAmountTypeService.UpdateOtherAmountType(OtherAmountType);
                }

                if (!OtherAmountType.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", OtherAmountType.Message);
                }
                else
                {
                    return Json(OtherAmountType);
                }

                OtherAmountType.Message = "";
                return PartialView(OtherAmountType);
            }

            OtherAmountType.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(OtherAmountType);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.OtherAmountType, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteOtherAmountType(int id)
        {
            OtherAmountTypeModel objViewModel = new OtherAmountTypeModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = OtherAmountTypeService.DeleteOtherAmountType(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }


    }
}