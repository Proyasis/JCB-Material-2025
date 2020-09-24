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
    public class CustomerTypeController : BaseController
    {
        private ICustomerTypeService CustomerTypeService;

        public CustomerTypeController(ICustomerTypeService objCustomerTypeService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.CustomerTypeService = objCustomerTypeService;
        }

        [HttpGet]
        public IActionResult CustomerTypeList()
        {
            return View();
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.CustomerType, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditCustomerType(byte? id)
        {
            var CustomerType = CustomerTypeService.GetCustomerTypeById(id ?? 0);
            if (CustomerType == null)
            {
                CustomerType = new CustomerTypeModel();
            }
            return PartialView(CustomerType);
        }

        [HttpPost]
        public IActionResult AddEditCustomerType(CustomerTypeModel CustomerType)
        {

            if (ModelState.IsValid)
            {
                if (CustomerType.RowKey == 0)
                {
                    CustomerType = CustomerTypeService.CreateCustomerType(CustomerType);
                }
                else
                {
                    CustomerType = CustomerTypeService.UpdateCustomerType(CustomerType);
                }

                if (!CustomerType.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", CustomerType.Message);
                }
                else
                {
                    return Json(CustomerType);
                }

                CustomerType.Message = "";
                return PartialView(CustomerType);
            }

            CustomerType.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(CustomerType);

        }

        public JsonResult GetAllCustomerType(string searchText)
        {
            int page = 1, rows = 15;
            List<CustomerTypeModel> CustomerTypeList = new List<CustomerTypeModel>();
            CustomerTypeList = CustomerTypeService.GetAllCustomerType(searchText);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = CustomerTypeList.Count();
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = CustomerTypeList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.RentType, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteCustomerType(byte id)
        {
            CustomerTypeModel objViewModel = new CustomerTypeModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = CustomerTypeService.DeleteCustomerType(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckCustomerTypeNameExists(string CustomerTypeName, byte RowKey)
        {
            CustomerTypeModel model = new CustomerTypeModel();
            model.RowKey = RowKey;
            model.CustomerTypeName = CustomerTypeName;
            model = CustomerTypeService.CheckCustomerTypeNameExists(model);
            return Json(model.IsSuccessful);
        }
    }

}
namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerTypeApiController : ControllerBase
    {
        private ICustomerTypeService customerTypeService;

        public CustomerTypeApiController(ICustomerTypeService objCustomerTypeService)
        {
            this.customerTypeService = objCustomerTypeService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditCustomerType")]
        public ActionResult<CustomerTypeModel> AddEditCustomerType(CustomerTypeModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = customerTypeService.CreateCustomerType(model);
                }
                else
                {
                    model = customerTypeService.UpdateCustomerType(model);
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
        [HttpGet("GetAllCustomerType")]
        public ActionResult<List<CustomerTypeModel>> GetAllCustomerType()
        {
            return customerTypeService.GetAllCustomerType("");
        }
    }
}