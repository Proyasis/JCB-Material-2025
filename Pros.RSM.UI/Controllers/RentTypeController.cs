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
    public class RentTypeController : BaseController
    {
       private IRentTypeService rentTypeService;
       public RentTypeController(IRentTypeService objRentTypeService, IStaffService objStaffService,IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.rentTypeService = objRentTypeService;
        }
        [HttpGet]
        public IActionResult RentTypeList()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetRentType(string searchText)
        {
            int page = 1, rows = 10;

            List<RentTypeModel> RentTypeList = new List<RentTypeModel>();
            RentTypeList = rentTypeService.GetAllRentType(searchText);

            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int totalRecords = RentTypeList.Count();
            var totalPages = (int)Math.Ceiling((float)totalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPages,
                page,
                records = totalRecords,
                rows = RentTypeList
            };
            return Ok(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.RentType, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditRentType(byte? id)
        {
            var RentType = rentTypeService.GetRentTypeById(id ?? 0);
            if (RentType == null)
            {
                RentType = new RentTypeModel();
            }
            return PartialView(RentType);
        }

        [HttpPost]
        public IActionResult AddEditRentType(RentTypeModel RentType)
        {

            if (ModelState.IsValid)
            {
                if (RentType.RowKey == 0)
                {
                    RentType = rentTypeService.CreateRentType(RentType);
                }
                else
                {
                    RentType = rentTypeService.UpdateRentType(RentType);
                }

                if (!RentType.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", RentType.Message);
                }
                else
                {
                    return Json(RentType);
                }

                RentType.Message = "";
                return PartialView(RentType);
            }

            RentType.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(RentType);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.RentType, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteRentType(Int16 id)
        {
            RentTypeModel objViewModel = new RentTypeModel();

            //objViewModel.RowKey = id;
            //try
            //{
            //    objViewModel = rentTypeService.DeleteRentType(objViewModel);
            //}
            //catch (Exception)
            //{
            //    objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            //}
            return Json(objViewModel);
        }



    }
}

namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RentTypeApiController : ControllerBase
    {
        private IRentTypeService RentTypeService;

        public RentTypeApiController(IRentTypeService objRentTypeService)
        {
            this.RentTypeService = objRentTypeService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditRentType")]
        public ActionResult<RentTypeModel> AddEditRentType(RentTypeModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = RentTypeService.CreateRentType(model);
                }
                else
                {
                    model = RentTypeService.UpdateRentType(model);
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
        [HttpGet("GetAllRentType")]
        public ActionResult<List<RentTypeModel>> GetAllRentType()
        {
            return RentTypeService.GetAllRentType("");
        }
    }
}