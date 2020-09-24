using System;
using System.Web;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using NToastNotify;

namespace Pros.RSM.UI.Controllers
{
    public class VehicleSubTypeController : BaseController
    {
        private IVehicleSubTypeService VehicleSubTypeService;
        public ISelectListService selectListService;
        // VehicleSubTypeModel model = new VehicleSubTypeModel();
        public VehicleSubTypeController(IVehicleSubTypeService objVehicleSubTypeService, ISelectListService objselectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.VehicleSubTypeService = objVehicleSubTypeService;
            this.selectListService = objselectListService;
        }

        [HttpGet]
        public IActionResult VehicleSubTypeList()
        {

            VehicleSubTypeModel model = new VehicleSubTypeModel();
            model.VehicleTypes = selectListService.FillVehicleTypes();
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleSubType, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditVehicleSubType(byte? id)
        {


            var VehicleSubType = VehicleSubTypeService.GetVehicleSubTypeById(id ?? 0);
            if (VehicleSubType == null)
            {
                VehicleSubType = new VehicleSubTypeModel();
            }

            return PartialView(VehicleSubType);
        }

        [HttpPost]
        public IActionResult AddEditVehicleSubType(VehicleSubTypeModel VehicleSubType)
        {
            VehicleSubTypeModel model = new VehicleSubTypeModel();
            
            if (ModelState.IsValid)
            {
                if (VehicleSubType.RowKey == 0)
                {
                    VehicleSubType = VehicleSubTypeService.CreateVehicleSubType(VehicleSubType);
                }
                else
                {
                    VehicleSubType = VehicleSubTypeService.UpdateVehicleSubType(VehicleSubType);
                }

                if (!VehicleSubType.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", VehicleSubType.Message);
                }
                else
                {
                    return Json(VehicleSubType);
                }
                VehicleSubType.VehicleTypes = selectListService.FillVehicleTypes();
                VehicleSubType.Message = "";
                return PartialView(VehicleSubType);
            }
            VehicleSubType.VehicleTypes = selectListService.FillVehicleTypes();
            VehicleSubType.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(VehicleSubType);

        }

        public JsonResult GetAllVehicleSubType(string searchText, byte VehicleType)
        {
            int page = 1, rows = 15;
            List<VehicleSubTypeModel> VehicleSubTypeList = new List<VehicleSubTypeModel>();
            VehicleSubTypeList = VehicleSubTypeService.GetAllVehicleSubType(searchText, VehicleType);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = VehicleSubTypeList.Count();
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = VehicleSubTypeList
            };
            return Json(jsonData);
        }

        [HttpPost]
        public JsonResult GetSelectedVehicleSubTypes(byte? VehicleType)
        {

            int page = 1, rows = 15;
            List<VehicleSubTypeModel> VehicleSubTypeList = new List<VehicleSubTypeModel>();
            VehicleSubTypeList = VehicleSubTypeService.GetSelectedVehicleSubTypes(VehicleType);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = VehicleSubTypeList.Count();
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = VehicleSubTypeList
            };
            return Json(jsonData);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.VehicleSubType, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteVehicleSubType(byte id)
        {
            VehicleSubTypeModel objViewModel = new VehicleSubTypeModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = VehicleSubTypeService.DeleteVehicleSubType(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckVehicleSubTypeNameExists(string VehicleSubTypeName, byte RowKey)
        {
            VehicleSubTypeModel model = new VehicleSubTypeModel();
            model.RowKey = RowKey;
            model.VehicleSubTypeName = VehicleSubTypeName;
            model = VehicleSubTypeService.CheckVehicleSubTypeNameExists(model);
            return Json(model.IsSuccessful);
        }
    }
}

namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleSubTypeApiController : ControllerBase
    {
        private IVehicleSubTypeService vehicleSubTypeService;

        public VehicleSubTypeApiController(IVehicleSubTypeService objVehicleSubTypeService)
        {
            this.vehicleSubTypeService = objVehicleSubTypeService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditVehicleSubType")]
        public ActionResult<VehicleSubTypeModel> AddEditVehicleType(VehicleSubTypeModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = vehicleSubTypeService.CreateVehicleSubType(model);
                }
                else
                {
                    model = vehicleSubTypeService.UpdateVehicleSubType(model);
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
        [HttpGet("GetAllVehicleSubType")]
        public ActionResult<List<VehicleSubTypeModel>> GetAllVehicleSubType()
        {
            return vehicleSubTypeService.GetAllVehicleSubType("", 0);
        }

        //[ValidateAntiForgeryToken]
        [HttpGet("GetSelectedVehicleSubTypes")]
        public ActionResult<List<VehicleSubTypeModel>> GetSelectedVehicleSubTypes(byte vehicleType)
        {
            return vehicleSubTypeService.GetSelectedVehicleSubTypes(vehicleType);
        }
    }
}