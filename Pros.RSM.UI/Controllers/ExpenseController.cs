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
    public class ExpenseController : BaseController
    {
        private IExpenseService ExpenseService;

        public ISelectListService selectListService;


        public ExpenseController(IExpenseService objExpenseService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.ExpenseService = objExpenseService;
            this.selectListService = objSelectListService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Expense, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult ExpenseList()
        {
            ExpenseModel model = new ExpenseModel();
            model.ExpenseTypes = selectListService.FillExpenseTypes();
            model.SpentByStaffs = selectListService.FillStaffs();

            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Expense, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditExpense(long? id)
        {
            ExpenseModel model = new ExpenseModel();
            var Expense = ExpenseService.GetExpenseById(id ?? 0);
            if (Expense == null)
            {
                Expense = new ExpenseModel();

            }
            FillDropdownList(Expense);
            return PartialView(Expense);
        }

        [HttpPost]
        public IActionResult AddEditExpense(ExpenseModel Expense)
        {

            if (ModelState.IsValid)
            {
                if (Expense.RowKey == 0)
                {
                    Expense = ExpenseService.CreateExpense(Expense);
                }
                else
                {
                    Expense = ExpenseService.UpdateExpense(Expense);
                }

                if (!Expense.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Expense.Message);
                }
                else
                {
                    return Json(Expense);
                }
                FillDropdownList(Expense);
                Expense.Message = "";
                return PartialView(Expense);
            }
            FillDropdownList(Expense);
            Expense.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Expense);

        }

        public JsonResult GetAllExpense(String searchText, byte ExpenseType, int StaffKey, int page, int rows, string sidx, string sord)
        {
            List<ExpenseModel> ExpenseList = new List<ExpenseModel>();
            ExpenseModel model = new ExpenseModel();
            model.ExpenseTypeName = searchText;
            model.ExpenseTypeKey = ExpenseType;
            model.SpentByStaffKey = StaffKey;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            ExpenseList = ExpenseService.GetAllExpense(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = ExpenseList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Expense, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteExpense(long id)
        {
            ExpenseModel objViewModel = new ExpenseModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = ExpenseService.DeleteExpense(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [HttpGet]
        public JsonResult CheckExpenseNameExists(string ExpenseName, long RowKey)
        {
            ExpenseModel model = new ExpenseModel();
            model.RowKey = RowKey;
            //model.ExpenseName = ExpenseName;
            model = ExpenseService.CheckExpenseNameExists(model);
            return Json(model.IsSuccessful);
        }

        [HttpGet]
        public JsonResult GetExpenseTypeDetailById(byte? ExpenseTypeKey)
        {
            return Json(ExpenseService.GetExpenseTypeDetailById(ExpenseTypeKey ?? 0));
        }
        private void FillDropdownList(ExpenseModel model)
        {
            model.ExpenseTypes = selectListService.FillExpenseTypes();
            model.SpentByStaffs = selectListService.FillStaffs();
            model.Vehicles = selectListService.FillVehicle();
        }

    }
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseApiController : ControllerBase
    {
        private IExpenseService ExpenseService;
        public ISelectListService selectListService;
        public ExpenseApiController(IExpenseService objExpenseService, ISelectListService objSelectListService)
        {
            this.ExpenseService = objExpenseService;
            this.selectListService = objSelectListService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditExpense")]
        public ActionResult<ExpenseModel> AddEditExpense(ExpenseModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = ExpenseService.CreateExpense(model);
                }
                else
                {
                    model = ExpenseService.UpdateExpense(model);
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
        [HttpGet("AddEditExpense")]
        public ActionResult<ExpenseModel> AddEditExpense(int? id)
        {
            var Expense = ExpenseService.GetExpenseById(id ?? 0);
            if (Expense == null)
            {
                Expense = new ExpenseModel();
            }
            FillDropdownList(Expense);
            Expense.HideStaffKey = new short[] { DbConstants.Designation.Driver, DbConstants.Designation.Operator, DbConstants.Designation.Cleaner }.Contains(DbConstants.User.DesignationKey)?DbConstants.User.StaffKey:null;
            return Expense;
        }

        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Expense, ActionCode = ActionConstants.Delete)]
        [HttpDelete("{id}")]
        public ActionResult<ExpenseModel> DeleteExpense(long id)
        {
            ExpenseModel model = new ExpenseModel();

            model.RowKey = id;
            try
            {
                model = ExpenseService.DeleteExpense(model);
            }
            catch (Exception)
            {
                model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return model;
        }
        //[ValidateAntiForgeryToken]
        [HttpGet("GetAllExpense")]
        public ActionResult<List<ExpenseModel>> GetAllExpense(string ExpenseName, int PageIndex, int PageSize)
        {
            ExpenseModel model = new ExpenseModel();
            model.ExpenseTypeName = ExpenseName;
            model.PageIndex = PageIndex;
            model.PageSize = PageSize;
            var result = ExpenseService.GetAllExpense(model);
            return new JsonResult(new { results = result, total = model.TotalRecords });
        }

        //[ValidateAntiForgeryToken]
        [HttpGet("GetSelectedExpenses")]
        public ActionResult<List<ExpenseModel>> GetSelectedExpenses(byte expenseTypeKey)
        {
            return ExpenseService.GetSelectedExpenses(expenseTypeKey);
        }
        [HttpGet("GetExpenseTypeDetailById")]
        public ActionResult<ExpenseTypeModel> GetExpenseTypeDetailById(byte? ExpenseTypeKey)
        {
            return ExpenseService.GetExpenseTypeDetailById(ExpenseTypeKey ?? 0);
        }
        private void FillDropdownList(ExpenseModel model)
        {
            model.ExpenseTypes = selectListService.FillExpenseTypes();
            model.SpentByStaffs = selectListService.FillStaffs();
            model.Vehicles = selectListService.FillVehicle();
        }
    }
}
