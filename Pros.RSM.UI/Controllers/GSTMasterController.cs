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
    public class GSTMasterController : BaseController
    {
        private IGSTMasterService vehicleTypeService;

        public GSTMasterController(IGSTMasterService objGSTMasterService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.vehicleTypeService = objGSTMasterService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.GSTMaster, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult GSTMasterList()
        {
            return View();
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.GSTMaster, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditGSTMaster(long? id)
        {
            var GSTMaster = vehicleTypeService.GetGSTMasterById(id ?? 0);
            if (GSTMaster == null)
            {
                GSTMaster = new GSTMasterModel();
            }
            return PartialView(GSTMaster);
        }

        [HttpPost]
        public IActionResult AddEditGSTMaster(GSTMasterModel GSTMaster)
        {

            if (ModelState.IsValid)
            {
                if (GSTMaster.RowKey == 0)
                {
                    GSTMaster = vehicleTypeService.CreateGSTMaster(GSTMaster);
                }
                else
                {
                    GSTMaster = vehicleTypeService.UpdateGSTMaster(GSTMaster);
                }

                if (!GSTMaster.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", GSTMaster.Message);
                }
                else
                {
                    return Json(GSTMaster);
                }

                GSTMaster.Message = "";
                return PartialView(GSTMaster);
            }

            GSTMaster.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(GSTMaster);

        }

        public JsonResult GetAllGSTMaster(string searchText)
        {
            int page = 1, rows = 15;
            List<GSTMasterModel> GSTMasterList = new List<GSTMasterModel>();
            GSTMasterList = vehicleTypeService.GetAllGSTMaster(searchText);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = GSTMasterList.Count();
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = GSTMasterList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.RentType, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteGSTMaster(long id)
        {
            GSTMasterModel objViewModel = new GSTMasterModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = vehicleTypeService.DeleteGSTMaster(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
    }
}