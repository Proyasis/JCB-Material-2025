using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.UI.Controllers
{
    public class VehicleTypeController : BaseController
    {
        private IVehicleTypeService vehicleTypeService;
        private ISelectListService selectListService;
        public VehicleTypeController(IVehicleTypeService objVehicleTypeService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.vehicleTypeService = objVehicleTypeService;
            this.selectListService = objSelectListService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleType, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult VehicleTypeList()
        {
            return View();
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleType, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditVehicleType(byte? id)
        {
            var VehicleType = vehicleTypeService.GetVehicleTypeById(id ?? 0);
            if (VehicleType == null)
            {
                VehicleType = new VehicleTypeModel();
            }
            VehicleType.GSTMasters = selectListService.FillGSTMasters();
            return PartialView(VehicleType);
        }

        [HttpPost]
        public IActionResult AddEditVehicleType(VehicleTypeModel VehicleType)
        {

            if (ModelState.IsValid)
            {
                if (VehicleType.RowKey == 0)
                {
                    VehicleType = vehicleTypeService.CreateVehicleType(VehicleType);
                }
                else
                {
                    VehicleType = vehicleTypeService.UpdateVehicleType(VehicleType);
                }

                if (!VehicleType.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", VehicleType.Message);
                }
                else
                {
                    return Json(VehicleType);
                }
                VehicleType.GSTMasters = selectListService.FillGSTMasters();
                VehicleType.Message = "";
                return PartialView(VehicleType);
            }
            VehicleType.GSTMasters = selectListService.FillGSTMasters();
            VehicleType.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(VehicleType);

        }

        public JsonResult GetAllVehicleType(string searchText)
        {
            int page = 1, rows = 15;
            List<VehicleTypeModel> VehicleTypeList = new List<VehicleTypeModel>();
            VehicleTypeList = vehicleTypeService.GetAllVehicleType(searchText);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = VehicleTypeList.Count();
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = VehicleTypeList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.RentType, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteVehicleType(byte id)
        {
            VehicleTypeModel objViewModel = new VehicleTypeModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = vehicleTypeService.DeleteVehicleType(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckVehicleTypeNameExists(string VehicleTypeName, byte RowKey)
        {
            VehicleTypeModel model = new VehicleTypeModel();
            model.RowKey = RowKey;
            model.VehicleTypeName = VehicleTypeName;
            model = vehicleTypeService.CheckVehicleTypeNameExists(model);
            return Json(model.IsSuccessful);
        }
    }
}

namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleTypeApiController : ControllerBase
    {
        private IVehicleTypeService vehicleTypeService;

        public VehicleTypeApiController(IVehicleTypeService objVehicleTypeService)
        {
            this.vehicleTypeService = objVehicleTypeService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditVehicleType")]
        public ActionResult<VehicleTypeModel> AddEditVehicleType(VehicleTypeModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = vehicleTypeService.CreateVehicleType(model);
                }
                else
                {
                    model = vehicleTypeService.UpdateVehicleType(model);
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
        [HttpGet("GetAllVehicleType")]
        public ActionResult<List<VehicleTypeModel>> GetAllVehicleType()
        {
            return vehicleTypeService.GetAllVehicleType("");
        }
    }
}