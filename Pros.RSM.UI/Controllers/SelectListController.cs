using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.UI.Controllers
{
    public class SelectListController : Controller
    {

        private ISelectListService selectListService;

        public SelectListController(ISelectListService objSelectListService)
        {
            this.selectListService = objSelectListService;
        }

        [HttpGet]
        public JsonResult FillVehicle()
        {
            return Json(selectListService.FillVehicle());
        }

        [HttpGet]
        public JsonResult FillVehicleTypes()
        {
            return Json(selectListService.FillVehicleTypes());
        }

        [HttpGet]
        public JsonResult FillExpenseTypes()
        {
            return Json(selectListService.FillExpenseTypes());
        }
        //[HttpGet]
        //public JsonResult FillVehicleSubTypeById(byte? VehicleTypeKey)
        //{
        //    return Json(selectListService.FillVehicleSubTypeById(VehicleTypeKey ?? 0));
        //}

        [HttpGet]
        public JsonResult FillVehicleById(short? VehicleTypeKey)
        {
            return Json(selectListService.FillVehicleById(VehicleTypeKey ?? 0));
        }

        [HttpGet]
        public JsonResult FillStaffById(byte? DesignationKey)
        {
            return Json(selectListService.FillStaffById(DesignationKey ?? 0));
        }

        [HttpGet]
        public JsonResult FillCustomers(byte? CustomerTypeKey)
        {
            return Json(selectListService.FillCustomers());
        }
        [HttpGet]
        public JsonResult FillCustomerById(byte? CustomerTypeKey)
        {
            return Json(selectListService.FillCustomerById(CustomerTypeKey ?? 0));
        }
        [HttpGet]
        public JsonResult FillCustomerDetailById(long? CustomerKey)
        {
            CustomerModel model = new CustomerModel();
            model = selectListService.FillCustomerDetailById(CustomerKey ?? 0);
            if (model != null)
            {
                model.OpeningBalance = selectListService.FillCustomerBalanceById(CustomerKey ?? 0);
            }

            return new JsonResult(model);
        }

        [HttpGet]
        public JsonResult FillCustomersByText(string query)
        {
            return Json(selectListService.FillCustomersByText(query));
        }

        [HttpGet]
        public JsonResult FillSiteById(int? CustomerKey)
        {
            return Json(selectListService.FillSiteById(CustomerKey ?? 0));
        }

        [HttpGet]
        public JsonResult FillSiteDetailById(int? SiteKey)
        {
            return Json(selectListService.FillSiteDetailById(SiteKey ?? 0));
        }
        [HttpGet]
        public JsonResult FillSuppliers()
        {
            return Json(selectListService.FillSuppliers());
        }

        [HttpGet]
        public JsonResult FillSupplierDetailById(long? SupplierKey)
        {
            SupplierModel model = new SupplierModel();
            model = selectListService.FillSupplierDetailById(SupplierKey ?? 0);
            if (model != null)
            {
                //model.OpeningBalance = selectListService.FillCustomerBalanceById(Supplier ?? 0);
            }

            return new JsonResult(model);
        }

        [HttpGet]
        public JsonResult FillSuppliersByText(string query)
        {
            return Json(selectListService.FillSuppliersByText(query));
        }
        [HttpGet]
        public JsonResult FillInvoiceTripById(long? CustomerKey)
        {
            return Json(selectListService.FillInvoiceTripById(CustomerKey ?? 0));
        }
        [HttpGet]
        public JsonResult FillGSTMaster()
        {
            return Json(selectListService.FillGSTMasters());
        }
    }
}

namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SelectListApiController : ControllerBase
    {
        private ISelectListService selectListService;

        public SelectListApiController(ISelectListService objSelectListService)
        {
            this.selectListService = objSelectListService;
        }

        [HttpGet("FillVehicle")]
        public JsonResult FillVehicle()
        {
            return new JsonResult(selectListService.FillVehicle());
        }

        [HttpGet("FillVehicleTypes")]
        public JsonResult FillVehicleTypes()
        {
            return new JsonResult(selectListService.FillVehicleTypes());
        }

        //[HttpGet("FillVehicleSubTypeById")]
        //public JsonResult FillVehicleSubTypeById(byte? VehicleTypeKey)
        //{
        //    return new JsonResult(selectListService.FillVehicleSubTypeById(VehicleTypeKey ?? 0));
        //}

        [HttpGet("FillVehicleById")]
        public JsonResult FillVehicleById(short? VehicleTypeKey)
        {
            return new JsonResult(selectListService.FillVehicleById(VehicleTypeKey ?? 0));
        }

        [HttpGet("FillStaffById")]
        public JsonResult FillStaffById(byte? DesignationKey)
        {
            return new JsonResult(selectListService.FillStaffById(DesignationKey ?? 0));
        }
        [HttpGet("FillCustomers")]
        public JsonResult FillCustomers()
        {
            return new JsonResult(selectListService.FillCustomers());
        }
        [HttpGet("FillCustomerById")]
        public JsonResult FillCustomerById(byte? CustomerTypeKey)
        {
            return new JsonResult(selectListService.FillCustomerById(CustomerTypeKey ?? 0));
        }
        [HttpGet("FillCustomerDetailById")]
        public JsonResult FillCustomerDetailById(long? CustomerKey)
        {
            CustomerModel model = new CustomerModel();
            model = selectListService.FillCustomerDetailById(CustomerKey ?? 0);
            if (model != null)
            {
                model.OpeningBalance = selectListService.FillCustomerBalanceById(CustomerKey ?? 0);
            }

            return new JsonResult(model);
        }

        [HttpGet("FillSiteById")]
        public JsonResult FillSiteById(int? CustomerKey)
        {
            return new JsonResult(selectListService.FillSiteById(CustomerKey ?? 0));
        }
        [HttpGet("FillSiteDetailById")]
        public JsonResult FillSiteDetailById(int? SiteKey)
        {
            return new JsonResult(selectListService.FillSiteDetailById(SiteKey ?? 0));
        }
    }
}