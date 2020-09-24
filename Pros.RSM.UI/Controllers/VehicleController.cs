using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.UI;

namespace Pros.RSM.UI.Controllers
{
    public class VehicleController : BaseController
    {
        private IVehicleService VehicleService;

        public ISelectListService selectListService;


        public VehicleController(IVehicleService objVehicleService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.VehicleService = objVehicleService;
            this.selectListService = objSelectListService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Vehicle, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult VehicleList()
        {
            VehicleModel model = new VehicleModel();
            FillDropdownLists(model);
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Vehicle, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditVehicle(byte? id)
        {
            var Vehicle = VehicleService.GetVehicleById(id ?? 0);
            if (Vehicle == null)
            {
                Vehicle = new VehicleModel();
            }
            FillDropdownLists(Vehicle);
            return PartialView(Vehicle);
        }

        [HttpPost]
        public IActionResult AddEditVehicle(VehicleModel Vehicle)
        {

            if (ModelState.IsValid)
            {
                if (Vehicle.RowKey == 0)
                {
                    Vehicle = VehicleService.CreateVehicle(Vehicle);
                }
                else
                {
                    Vehicle = VehicleService.UpdateVehicle(Vehicle);
                }

                if (!Vehicle.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Vehicle.Message);
                }
                else
                {
                    return Json(Vehicle);
                }
                FillDropdownLists(Vehicle);
                Vehicle.Message = "";
                return PartialView(Vehicle);
            }
            FillDropdownLists(Vehicle);
            Vehicle.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Vehicle);

        }

        public JsonResult GetAllVehicle(String searchText, byte VehicleType)
        {
            int page = 1, rows = 15;
            List<VehicleModel> VehicleList = new List<VehicleModel>();
            VehicleList = VehicleService.GetAllVehicle(searchText ?? "", VehicleType);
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

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Vehicle, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteVehicle(int id)
        {
            VehicleModel objViewModel = new VehicleModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = VehicleService.DeleteVehicle(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckVehicleNameExists(string VehicleName, byte RowKey)
        {
            VehicleModel model = new VehicleModel();
            model.RowKey = RowKey;
            model.VehicleName = VehicleName;
            model = VehicleService.CheckVehicleNameExists(model);
            return Json(model.IsSuccessful);
        }





        private void FillDropdownLists(VehicleModel model)
        {
            model.VehicleTypes = selectListService.FillVehicleTypes();
            model.RentTypes = selectListService.FillRentTypes();
            TripModel tripModel = selectListService.FillGSTDetails();
            if (tripModel != null)
            {
                model.GSTPer = model.GSTPer == null ? tripModel.IGSTPer : model.GSTPer;
            }
            //model.VehicleSubTypes = selectListService.FillVehicleSubTypeById(model.VehicleTypeKey);
        }
    }
}

namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleApiController : ControllerBase
    {
        private IVehicleService vehicleService;

        public VehicleApiController(IVehicleService objVehicleService)
        {
            this.vehicleService = objVehicleService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditVehicle")]
        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Vehicle, ActionCode = ActionConstants.AddEdit)]
        public ActionResult<VehicleModel> AddEditVehicle(VehicleModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = vehicleService.CreateVehicle(model);
                }
                else
                {
                    model = vehicleService.UpdateVehicle(model);
                }

                if (model.Message != AppConstants.Common.SUCCESS)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                //else
                //{
                //    return Json(model);
                //}

                return model;
            }
            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return model;
        }

        //[ValidateAntiForgeryToken]
        [HttpGet("GetAllVehicle")]
        public ActionResult<List<VehicleModel>> GetAllVehicle()
        {
            return vehicleService.GetAllVehicle("", 0);
        }

        //[ValidateAntiForgeryToken]
        //[HttpGet("GetSelectedVehicles")]
        //public ActionResult<List<VehicleModel>> GetSelectedVehicles(byte vehicleTypeKey, Int16 vehicleSubTypeKey)
        //{
        //    return vehicleService.GetSelectedVehicles(vehicleTypeKey, vehicleSubTypeKey);
        //}
    }
}