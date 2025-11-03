using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pros.RSM.UI.Controllers
{
    public class CustomerController : BaseController
    {
        private ICustomerService CustomerService;

        public ISelectListService selectListService;


        public CustomerController(ICustomerService objCustomerService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.CustomerService = objCustomerService;
            this.selectListService = objSelectListService;
        }

        [HttpGet]
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Customer, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult CustomerList(bool? due, long CustomerKey)
        {
            CustomerModel model = new CustomerModel();
            model.CustomerTypes = selectListService.FillCustomerTypes();
            model.Sites = selectListService.FillSiteById1(CustomerKey);
            model.isBalanceDue = due ?? false;
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Customer, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditCustomer(long? id)
        {
            CustomerModel model = new CustomerModel();
            var Customer = CustomerService.GetCustomerById(id ?? 0);
            if (Customer == null)
            {
                Customer = new CustomerModel();
            }
            Customer.States = selectListService.FillStates();
            return PartialView(Customer);
        }

        [HttpPost]
        public IActionResult AddEditCustomer(CustomerModel Customer)
        {

            if (ModelState.IsValid)
            {
                if (Customer.RowKey == 0)
                {
                    Customer = CustomerService.CreateCustomer(Customer);
                }
                else
                {
                    Customer = CustomerService.UpdateCustomer(Customer);
                }

                if (!Customer.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Customer.Message);
                }
                else
                {
                    Customer.States = selectListService.FillStates();
                    return Json(Customer);
                }

                Customer.Message = "";
                Customer.States = selectListService.FillStates();
                return PartialView(Customer);
            }

            Customer.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            Customer.States = selectListService.FillStates();
            return PartialView(Customer);

        }

        public JsonResult GetAllCustomer(String searchText, int page, int rows, string sidx, string sord, string Sites)
      {
            List<CustomerModel> CustomerList = new List<CustomerModel>();
            CustomerModel model = new CustomerModel();
            model.CustomerName = searchText;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            model.Sitekey = Sites;
            CustomerList = CustomerService.GetAllCustomer(model);
            model.Sites = selectListService.FillSiteById1(model.CustomerKey);


            var totalPage = (int)Math.Ceiling(model.TotalRecords / (float)rows);
            var jsonData = new
            {
                total = totalPage,
                page,
                records = model.TotalRecords,
                rows = CustomerList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Customer, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteCustomer(long id)
        {
            CustomerModel objViewModel = new CustomerModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = CustomerService.DeleteCustomer(objViewModel);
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
            CustomerModel model = new CustomerModel();
            model.RowKey = RowKey;
            model.MobileNumber = MobileNumber;
            model = CustomerService.CheckMobileNumberExists(model);
            return Json(model.IsSuccessful);
        }






    }

}
namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerApiController : ControllerBase
    {
        private ICustomerService customerService;

        public CustomerApiController(ICustomerService objCustomerService)
        {
            this.customerService = objCustomerService;
        }

        [HttpGet("AddEditCustomer")]
        public ActionResult<CustomerModel> AddEditCustomer(long? id)
        {
            var Customer = customerService.GetCustomerById(id ?? 0);
            if (Customer == null)
            {
                Customer = new CustomerModel();
            }
            return Customer;
        }
        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditCustomer")]
        public ActionResult<CustomerModel> AddEditCustomer(CustomerModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = customerService.CreateCustomer(model);
                }
                else
                {
                    model = customerService.UpdateCustomer(model);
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
        [HttpGet("GetAllCustomer")]
        public async Task<ActionResult> GetAllCustomer(string searchText, bool? IsBalanceDue)
        {
            int page = 1, rows = 10;
            List<CustomerModel> CustomerList = new List<CustomerModel>();
            CustomerModel model = new CustomerModel();
            model.CustomerName = searchText;
            model.isBalanceDue = IsBalanceDue ?? false;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = "RowKey";
            model.SortOrder = "asc";
            CustomerList = customerService.GetAllCustomer(model);
            var totalPage = (int)Math.Ceiling(model.TotalRecords / (float)rows);
            var jsonData = new
            {
                total = totalPage,
                page,
                records = model.TotalRecords,
                rows = CustomerList
            };
            return Ok(jsonData);
        }

        //[ValidateAntiForgeryToken]
        [HttpGet("GetSelectedCustomer")]
        public ActionResult<List<CustomerModel>> GetSelectedCustomer(byte customerTypeKey)
        {
            return customerService.GetSelectedCustomer(customerTypeKey);
        }
    }
}