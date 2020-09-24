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
    public class OtherChargeController : BaseController
    {
        private IOtherChargeService OtherChargeService;
        public OtherChargeController(IOtherChargeService objOtherChargeService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.OtherChargeService = objOtherChargeService;
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.OtherCharge, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult OtherChargeList()
        {
            return View();
        }
        
        [HttpGet]
        public IActionResult GetOtherCharge(string searchText)
        {
            int page = 1, rows = 10;

            List<OtherChargeModel> OtherChargeList = new List<OtherChargeModel>();
            OtherChargeList = OtherChargeService.GetAllOtherCharge(searchText);

            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int totalRecords = OtherChargeList.Count();
            var totalPages = (int)Math.Ceiling((float)totalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPages,
                page,
                records = totalRecords,
                rows = OtherChargeList
            };
            return Ok(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.OtherCharge, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditOtherCharge(int? id)
        {
            var OtherCharge = OtherChargeService.GetOtherChargeById(id ?? 0);
            if (OtherCharge == null)
            {
                OtherCharge = new OtherChargeModel();
            }
            return PartialView(OtherCharge);
        }

        [HttpPost]
        public IActionResult AddEditOtherCharge(OtherChargeModel OtherCharge)
        {

            if (ModelState.IsValid)
            {
                if (OtherCharge.RowKey == 0)
                {
                    OtherCharge = OtherChargeService.CreateOtherCharge(OtherCharge);
                }
                else
                {
                    OtherCharge = OtherChargeService.UpdateOtherCharge(OtherCharge);
                }

                if (!OtherCharge.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", OtherCharge.Message);
                }
                else
                {
                    return Json(OtherCharge);
                }

                OtherCharge.Message = "";
                return PartialView(OtherCharge);
            }

            OtherCharge.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(OtherCharge);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.OtherCharge, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteOtherCharge(int id)
        {
            OtherChargeModel objViewModel = new OtherChargeModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = OtherChargeService.DeleteOtherCharge(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }



    }
}
