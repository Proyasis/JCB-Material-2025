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
    public class VehicleRentController : BaseController
    {

        private IVehicleRentService vehicleRentService;

        public ISelectListService selectListService;


        public VehicleRentController(IVehicleRentService objVehicleRentService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.vehicleRentService = objVehicleRentService;
            this.selectListService = objSelectListService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleRent, ActionCode = ActionConstants.MenuAccess)]

        [HttpGet]
        public IActionResult VehicleRentList()
        {
            VehicleRentModel model = new VehicleRentModel();
            FillDropdownLists(model);
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleRent, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditVehicleRent(byte? id)
        {
            var VehicleRent = vehicleRentService.GetVehicleRentById(id ?? 0);
            if (VehicleRent == null)
            {
                VehicleRent = new VehicleRentModel();
            }
            FillDropdownLists(VehicleRent);
            return View(VehicleRent);
        }

        [HttpPost]
        public IActionResult AddEditVehicleRent(VehicleRentModel VehicleRent)
        {

            if (ModelState.IsValid)
            {
                if (VehicleRent.RowKey == 0)
                {
                    VehicleRent = vehicleRentService.CreateVehicleRent(VehicleRent);
                }
                else
                {
                    VehicleRent = vehicleRentService.UpdateVehicleRent(VehicleRent);
                }

                if (!VehicleRent.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", VehicleRent.Message);
                }
                else
                {
                    return RedirectToAction("VehicleRentList");
                }
                FillDropdownLists(VehicleRent);
                VehicleRent.Message = "";
                return View(VehicleRent);
            }
            FillDropdownLists(VehicleRent);
            VehicleRent.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return View(VehicleRent);

        }

        public JsonResult GetAllVehicleRent(VehicleRentModel model)
        {
            int page = 1, rows = 15;
            List<VehicleRentModel> VehicleList = new List<VehicleRentModel>();
            VehicleList = vehicleRentService.GetAllVehicleRent(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = VehicleList.Count();
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = VehicleList
            };
            return Json(jsonData);
        }

        public IActionResult VehicleRentDetail(VehicleRentModel model)
        {

            model = vehicleRentService.FillVehicleRentDetails(model);
            return PartialView(model);
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleRent, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteVehicleRent(int id)
        {
            VehicleRentModel objViewModel = new VehicleRentModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = vehicleRentService.DeleteVehicleRent(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleRent, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteVehicleRentDetail(int id)
        {
            VehicleRentDetailModel model = new VehicleRentDetailModel();
            VehicleRentModel objViewModel = new VehicleRentModel();

            model.RowKey = id;
            try
            {
                objViewModel = vehicleRentService.DeleteVehicleRentDetail(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        private void FillDropdownLists(VehicleRentModel model)
        {
            model.VehicleTypes = selectListService.FillVehicleTypes();
            model.Vehicles = selectListService.FillVehicleById(model.VehicleTypeKey);
            model.Customers = selectListService.FillCustomers();
        }
    }
}