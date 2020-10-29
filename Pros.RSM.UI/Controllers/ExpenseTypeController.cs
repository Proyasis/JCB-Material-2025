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
    public class ExpenseTypeController : BaseController
    {
        private IExpenseTypeService ExpenseTypeService;
        public ISelectListService selectListService;
        public ISharedService sharedService;
        public ExpenseTypeController(IExpenseTypeService objExpenseTypeService, ISelectListService objSelectListService, ISharedService objSharedService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.ExpenseTypeService = objExpenseTypeService;
            this.selectListService = objSelectListService;
            this.sharedService = objSharedService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.ExpenseType, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult ExpenseTypeList()
        {
            return View();
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.ExpenseType, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditExpenseType(int? id)
        {
            var ExpenseType = ExpenseTypeService.GetExpenseTypeById(id ?? 0);
            if (ExpenseType == null)
            {
                ExpenseType = new ExpenseTypeModel();
            }
            FillDropdownList(ExpenseType);
            ViewBag.HasPurchase = sharedService.CheckCompanyMenu(MenuConstants.PurchaseInvoice);
            return PartialView(ExpenseType);
        }

        [HttpPost]
        public IActionResult AddEditExpenseType(ExpenseTypeModel ExpenseType)
        {

            if (ModelState.IsValid)
            {
                if (ExpenseType.RowKey == 0)
                {
                    ExpenseType = ExpenseTypeService.CreateExpenseType(ExpenseType);
                }
                else
                {
                    ExpenseType = ExpenseTypeService.UpdateExpenseType(ExpenseType);
                }

                if (!ExpenseType.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", ExpenseType.Message);
                }
                else
                {
                    FillDropdownList(ExpenseType);
                    return Json(ExpenseType);
                }

                ExpenseType.Message = "";
                FillDropdownList(ExpenseType);
                return PartialView(ExpenseType);
            }

            ExpenseType.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            FillDropdownList(ExpenseType);
            return PartialView(ExpenseType);

        }

        public JsonResult GetAllExpenseType(string searchText)
        {
            int page = 1, rows = 15;
            List<ExpenseTypeModel> ExpenseTypeList = new List<ExpenseTypeModel>();
            ExpenseTypeList = ExpenseTypeService.GetAllExpenseType(searchText);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = ExpenseTypeList.Count();
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = ExpenseTypeList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.RentType, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteExpenseType(int id)
        {
            ExpenseTypeModel objViewModel = new ExpenseTypeModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = ExpenseTypeService.DeleteExpenseType(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckExpenseTypeNameExists(string ExpenseTypeName, int RowKey)
        {
            ExpenseTypeModel model = new ExpenseTypeModel();
            model.RowKey = RowKey;
            model.ExpenseTypeName = ExpenseTypeName;
            model = ExpenseTypeService.CheckExpenseTypeNameExists(model);
            return Json(model.IsSuccessful);
        }

        private void FillDropdownList(ExpenseTypeModel model)
        {

            model.UnitOfMeasures = selectListService.FillUnitOfMeasures();
            model.GSTMasters = selectListService.FillGSTMasters();
        }
    }
}
namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseTypeApiController : ControllerBase
    {
        private IExpenseTypeService ExpenseTypeService;

        public ExpenseTypeApiController(IExpenseTypeService objExpenseTypeService)
        {
            this.ExpenseTypeService = objExpenseTypeService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditExpenseType")]
        public ActionResult<ExpenseTypeModel> AddEditExpenseType(ExpenseTypeModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = ExpenseTypeService.CreateExpenseType(model);
                }
                else
                {
                    model = ExpenseTypeService.UpdateExpenseType(model);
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
        [HttpGet("GetAllExpenseType")]
        public ActionResult<List<ExpenseTypeModel>> GetAllExpenseType()
        {
            return ExpenseTypeService.GetAllExpenseType("");
        }
    }
}