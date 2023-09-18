using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Pros.RSM.UI.Controllers
{
    public class StaffAccountController : BaseController
    {

        private IStaffAccountService StaffAccountService;

        public ISelectListService selectListService;


        public StaffAccountController(IStaffAccountService objStaffAccountService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.StaffAccountService = objStaffAccountService;
            this.selectListService = objSelectListService;
        }


        [HttpGet]
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult StaffAccountList()
        {
            StaffDetailModel model = new StaffDetailModel();
            return View(model);
        }
        [HttpPost]
        public JsonResult GetAllStaffAccounts(String searchText, DateTime? FromDate, DateTime? ToDate, bool? IsBalanceDue, int page, int rows, string sidx, string sord)
        {
            List<StaffDetailModel> StaffList = new List<StaffDetailModel>();
            StaffDetailModel model = new StaffDetailModel();
            model.StaffName = searchText;
            model.isBalanceDue = IsBalanceDue ?? false;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            StaffList = StaffAccountService.GetAllStaffAccount(model);
            var totalPage = (int)Math.Ceiling(model.TotalRecords / (float)rows);
            var jsonData = new
            {
                total = totalPage,
                page,
                records = model.TotalRecords,
                rows = StaffList
            };
            return Json(jsonData);
        }

        [HttpGet]
        public JsonResult GetAllStaffPayments(int StaffKey, DateTime? FromDate, DateTime? ToDate, int page, int rows, string sidx, string sord)
        {
            List<StaffPaymentModel> paymentList = new List<StaffPaymentModel>();
            StaffDetailModel model = new StaffDetailModel();
            model.RowKey = StaffKey;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            paymentList = StaffAccountService.GetAllStaffPayment(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = paymentList
            };
            return Json(jsonData);
        }


        [HttpPost]
        public IActionResult StaffAccountDetails(StaffDetailModel model)
        {
            var paymentList = StaffAccountService.GetStaffAccountById(model);
            ViewBag.OpeningBalance = model.OpeningBalance;
            ViewBag.ClosingBalance = model.ClosingBalance;
            return PartialView(paymentList);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.View)]
        [HttpGet]
        public IActionResult ViewStaffAccount(int? id)
        {
            StaffDetailModel model = new StaffDetailModel();

            model = StaffAccountService.GetStaffDetailById(id ?? 0);
            model.ToDate = DateTimeUTC.Now;
            return View(model);

        }

        #region Receipt

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditStaffReceipt(long? id, int StaffKey)
        {
            var staffReceipt = StaffAccountService.GetStaffReceiptById(id ?? 0, StaffKey);

            return PartialView(staffReceipt);
        }

        [HttpPost]
        public IActionResult AddEditStaffReceipt(StaffReceiptModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = StaffAccountService.CreateStaffReceipt(model);
                }
                else
                {
                    model = StaffAccountService.UpdateStaffReceipt(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }

                model.Message = "";
                return Json(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(model);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaffReceipt(long id)
        {
            StaffReceiptModel objViewModel = new StaffReceiptModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = StaffAccountService.DeleteStaffReceipt(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        private void FillDropdowLists(StaffReceiptModel model)
        {

        }
        #endregion
        #region Payment

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditStaffPayment(long? id, int StaffKey)
        {
            var staffPayment = StaffAccountService.GetStaffPaymentById(id ?? 0, StaffKey);

            return PartialView(staffPayment);
        }

        [HttpPost]
        public IActionResult AddEditStaffPayment(StaffPaymentModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = StaffAccountService.CreateStaffPayment(model);
                }
                else
                {
                    model = StaffAccountService.UpdateStaffPayment(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }

                model.Message = "";
                return Json(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(model);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaffPayment(long id)
        {
            StaffPaymentModel objViewModel = new StaffPaymentModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = StaffAccountService.DeleteStaffPayment(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        #endregion
        #region Advance
        [HttpGet]
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.SalaryAdvance, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult SalaryAdvanceList()
        {
            StaffSalaryModel model = new StaffSalaryModel();
            ViewBag.Staffs = selectListService.FillStaffs();
            return View(model);
        }
        [HttpGet]
        public JsonResult GetAllStaffAdvances(int StaffKey, DateTime? FromDate, DateTime? ToDate, int page, int rows, string sidx, string sord)
        {
            List<StaffPaymentModel> advanceList = new List<StaffPaymentModel>();
            StaffDetailModel model = new StaffDetailModel();
            model.RowKey = StaffKey;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            advanceList = StaffAccountService.GetAllStaffAdvance(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = advanceList
            };
            return Json(jsonData);
        }

        [HttpGet]
        public JsonResult GetAllStaffReceipts(int StaffKey, DateTime? FromDate, DateTime? ToDate, int page, int rows, string sidx, string sord)
        {
            List<StaffPaymentModel> receiptList = new List<StaffPaymentModel>();
            StaffDetailModel model = new StaffDetailModel();
            model.RowKey = StaffKey;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            receiptList = StaffAccountService.GetAllStaffReceipt(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = receiptList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditStaffAdvance(long? id, int StaffKey)
        {
            var StaffAdvance = StaffAccountService.GetStaffAdvanceById(id ?? 0, StaffKey);

            return PartialView(StaffAdvance);
        }

        [HttpPost]
        public IActionResult AddEditStaffAdvance(StaffAdvanceModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = StaffAccountService.CreateStaffAdvance(model);
                }
                else
                {
                    model = StaffAccountService.UpdateStaffAdvance(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }

                model.Message = "";
                return Json(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(model);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffAccount, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaffAdvance(long id)
        {
            StaffAdvanceModel objViewModel = new StaffAdvanceModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = StaffAccountService.DeleteStaffAdvance(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        //private void FillDropdowLists(StaffAdvanceModel model)
        //{
        //    model.PaymentTypes = selectListService.FillPaymentTypes();
        //    if (model.DueAmount == null)
        //    {
        //        model.DueAmount = selectListService.FillPaymentTypeBalanceById(model.StaffKey, model.PaymentTypeKey ?? 0);
        //    }
        //}
        #endregion
        //#region Wage
        //[HttpGet]
        //[ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffWage, ActionCode = ActionConstants.MenuAccess)]
        //public IActionResult StaffWageList()
        //{

        //    StaffWageModel model = new StaffWageModel();
        //    model.Staffs = selectListService.FillStaffs();
        //    return View(model);
        //}
        //[HttpGet]
        //public JsonResult GetAllStaffWages(DateTime? FromDate, DateTime? ToDate, int? StaffKey, int page, int rows, string sidx, string sord)
        //{
        //    List<StaffWageModel> StaffList = new List<StaffWageModel>();
        //    StaffWageModel model = new StaffWageModel();
        //    model.StaffKey = StaffKey ?? 0;
        //    model.FromDate = FromDate;
        //    model.ToDate = ToDate;
        //    model.PageIndex = page;
        //    model.PageSize = rows;
        //    model.SortBy = sidx;
        //    model.SortOrder = sord;
        //    StaffList = StaffAccountService.GetAllStaffWage(model);
        //    var totalPage = (int)Math.Ceiling((float)model.TotalRecords / (float)rows);
        //    var jsonData = new
        //    {
        //        total = totalPage,
        //        page,
        //        records = model.TotalRecords,
        //        rows = StaffList
        //    };
        //    return Json(jsonData);
        //}

        //[HttpGet]
        //public JsonResult GetStaffWageDetailsById(long? id)
        //{
        //    List<StaffWageDetailModel> StaffList = new List<StaffWageDetailModel>();
        //    StaffList = StaffAccountService.GetStaffWageDetailsById(id ?? 0);
        //    var jsonData = new
        //    {
        //        rows = StaffList
        //    };
        //    return Json(jsonData);
        //}


        //[ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffWage, ActionCode = ActionConstants.AddEdit)]
        //[HttpGet]
        //public IActionResult AddEditStaffWage(long? id)
        //{
        //    var StaffAdvance = StaffAccountService.GetStaffWageById(id ?? 0);
        //    FillDropdowLists(StaffAdvance);
        //    if (StaffAdvance.RowKey == 0)
        //    {
        //        StaffAdvance.FromDate = DateTimeUTC.Now;
        //        StaffAdvance.ToDate = DateTimeUTC.Now;
        //        StaffAdvance.PaymentDate = DateTimeUTC.Now;
        //    }
        //    return PartialView(StaffAdvance);
        //}

        //[HttpPost]
        //public IActionResult AddEditStaffWage(StaffWageModel model)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        if (model.RowKey == 0)
        //        {
        //            model = StaffAccountService.CreateStaffWage(model);
        //        }
        //        else
        //        {
        //            model = StaffAccountService.UpdateStaffWage(model);
        //        }

        //        if (!model.IsSuccessful)
        //        {
        //            ModelState.AddModelError("error_msg", model.Message);
        //        }
        //        else
        //        {
        //            FillDropdowLists(model);
        //            return Json(model);
        //        }
        //        FillDropdowLists(model);
        //        model.Message = "";
        //        return PartialView(model);
        //    }
        //    FillDropdowLists(model);
        //    model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
        //    return PartialView(model);

        //}

        //[ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffWage, ActionCode = ActionConstants.Delete)]
        //[HttpPost]
        //public IActionResult DeleteStaffWage(long id)
        //{
        //    StaffWageModel objViewModel = new StaffWageModel();

        //    objViewModel.RowKey = id;
        //    try
        //    {
        //        objViewModel = StaffAccountService.DeleteStaffWage(objViewModel);
        //    }
        //    catch (Exception)
        //    {
        //        objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
        //    }
        //    return Json(objViewModel);
        //}

        //[ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffWage, ActionCode = ActionConstants.Delete)]
        //[HttpPost]
        //public IActionResult DeleteStaffWageDetail(long id)
        //{
        //    StaffWageDetailModel model = new StaffWageDetailModel();
        //    StaffWageModel objViewModel = new StaffWageModel();
        //    model.RowKey = id;
        //    try
        //    {
        //        objViewModel = StaffAccountService.DeleteStaffWageDetail(model);
        //    }
        //    catch (Exception)
        //    {
        //        objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
        //    }
        //    return Json(objViewModel);
        //}

        //[ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffWage, ActionCode = ActionConstants.Delete)]
        //[HttpPost]
        //public IActionResult DeleteStaffWageOther(long id)
        //{
        //    StaffOtherModel model = new StaffOtherModel();
        //    StaffWageModel objViewModel = new StaffWageModel();
        //    model.RowKey = id;
        //    try
        //    {
        //        objViewModel = StaffAccountService.DeleteStaffWageOther(model);
        //    }
        //    catch (Exception)
        //    {
        //        objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
        //    }
        //    return Json(objViewModel);
        //}

        //[HttpGet]
        //public JsonResult CheckOtherAmountTypeExists(int OtherAmountTypeKey)
        //{
        //    return Json(true);
        //}
        //[HttpGet]
        //public IActionResult GetWageTypeDetailById(DateTime? FromDate, DateTime? ToDate, int? StaffKey, byte? WageTypeKey)
        //{
        //    StaffWageDetailModel model = new StaffWageDetailModel();
        //    model = StaffAccountService.GetWageTypeDetailById(FromDate, ToDate, StaffKey ?? 0, WageTypeKey ?? 0);
        //    decimal StaffOldAmount = 0;
        //    if (StaffKey != null)
        //        StaffOldAmount = selectListService.FillStaffBalanceById(StaffKey ?? 0);
        //    return Ok(new { model, StaffOldAmount });
        //}
        //[HttpGet]
        //public IActionResult CheckOtherAmountTypeIsAddtion(int? id)
        //{
        //    StaffWageDetailModel model = new StaffWageDetailModel();
        //    var IsAddition = StaffAccountService.CheckOtherAmountTypeIsAddtion(id ?? 0);
        //    return Ok(IsAddition);
        //}

        //private void FillDropdowLists(StaffWageModel model)
        //{
        //    model.Staffs = selectListService.FillStaffsBySalaryType(DbConstants.SalaryType.Wage);
        //    model.WageTypes = selectListService.FillWageTypes();
        //    model.OtherAmountTypes = selectListService.FillOtherAmountTypes();
        //    if (model.StaffOldAmount == null)
        //    {
        //        model.StaffOldAmount = selectListService.FillStaffBalanceById(model.StaffKey);
        //    }
        //}
        //#endregion
        #region Salary
        [HttpGet]
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffSalary, ActionCode = ActionConstants.MenuAccess)]
        public IActionResult StaffSalaryList(byte? month, short? year)
        {
            StaffSalaryModel model = new StaffSalaryModel();
            if (month != null)
                model.SalaryMonthKey = month;
            if (year != null)
                model.SalaryYearKey = year;
            model.Staffs = selectListService.FillSalaryStaffs();
            model.SalaryTypes = selectListService.FillSalaryTypes();
            model.SalaryMonth = DateTimeUTC.Now;
            model.FromDate = DateTimeUTC.Now;
            model.ToDate = DateTimeUTC.Now;
            return View(model);
        }
        [HttpGet]
        public JsonResult GetAllStaffSalaries(DateTime? SalaryMonth, DateTime? FromDate, DateTime? ToDate, byte SalaryTypeKey, int? StaffKey, int page, int rows, string sidx, string sord)
        {
            List<StaffSalaryModel> StaffList = new List<StaffSalaryModel>();
            StaffSalaryModel model = new StaffSalaryModel();
            model.StaffKey = StaffKey ?? 0;
            model.SalaryMonthKey = (byte)(SalaryMonth ?? DateTimeUTC.Now).Month;
            model.SalaryYearKey = (short)(SalaryMonth ?? DateTimeUTC.Now).Year;
            model.FromDate = FromDate;
            model.ToDate = ToDate;
            model.SalaryTypeKey = SalaryTypeKey;

            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            StaffList = StaffAccountService.GetAllStaffSalary(model);
            var totalPage = (int)Math.Ceiling(model.TotalRecords / (float)rows);
            var jsonData = new
            {
                total = totalPage,
                page,
                records = model.TotalRecords,
                rows = StaffList
            };
            return Json(jsonData);
        }

        [HttpGet]
        public JsonResult GetStaffSalaryDetailsById(long? id)
        {
            List<StaffWageDetailModel> StaffList = new List<StaffWageDetailModel>();
            StaffList = StaffAccountService.GetStaffSalaryDetailsById(id ?? 0);
            var jsonData = new
            {
                rows = StaffList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffSalary, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditStaffSalary(long? id)
        {
            var StaffAdvance = StaffAccountService.GetStaffSalaryById(id ?? 0);
            FillDropdowLists(StaffAdvance);
            if (StaffAdvance.RowKey == 0)
            {
                StaffAdvance.FromDate = DateTimeUTC.Now;
                StaffAdvance.ToDate = DateTimeUTC.Now;
                StaffAdvance.PaymentDate = DateTimeUTC.Now;

            }
            return View(StaffAdvance);
        }

        [HttpPost]
        public IActionResult StaffSalaryDetail(StaffSalaryModel model)
        {
            StaffAccountService.FillSalaryDetails(model);
            FillDropdowLists(model);
            return PartialView(model);
        }

        [HttpPost]
        public IActionResult AddEditStaffSalary(StaffSalaryModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = StaffAccountService.CreateStaffSalary(model);
                }
                else
                {
                    model = StaffAccountService.UpdateStaffSalary(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }

               
                return Json(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return View(model);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffSalary, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaffSalary(long id)
        {
            StaffSalaryModel objViewModel = new StaffSalaryModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = StaffAccountService.DeleteStaffSalary(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffSalary, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaffSalaryOther(long id)
        {
            StaffOtherModel model = new StaffOtherModel();
            StaffSalaryModel objViewModel = new StaffSalaryModel();
            model.RowKey = id;
            try
            {
                objViewModel = StaffAccountService.DeleteStaffSalaryOther(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        private void FillDropdowLists(StaffSalaryModel model)
        {
            model.Staffs = selectListService.FillSalaryStaffs();
            model.WageTypes = selectListService.FillWageTypes();
            model.OtherAmountTypes = selectListService.FillOtherAmountTypes();
            model.SalaryMonthKey = model.SalaryMonthKey != 0 ? model.SalaryMonthKey : (byte)DateTimeUTC.Now.AddMonths(-1).Month;
            model.SalaryYearKey = model.SalaryYearKey != 0 ? model.SalaryYearKey : (short)DateTimeUTC.Now.AddMonths(-1).Year;
            if ((model.SalaryYearKey ?? 0) != 0 && (model.SalaryYearKey ?? 0) != 0)
                model.TotalWorkingDays = model.TotalWorkingDays != null ? model.TotalWorkingDays : (byte)DateTime.DaysInMonth(model.SalaryYearKey ?? 0, model.SalaryMonthKey ?? 0);

        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffSalary, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaffWageDetail(long id)
        {
            StaffWageDetailModel model = new StaffWageDetailModel();
            StaffSalaryModel objViewModel = new StaffSalaryModel();
            model.RowKey = id;
            try
            {
                objViewModel = StaffAccountService.DeleteStaffWageDetail(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckOtherAmountTypeExists(int OtherAmountTypeKey)
        {
            return Json(true);
        }
        [HttpGet]
        public IActionResult CheckOtherAmountTypeIsAddtion(int? id)
        {
            StaffWageDetailModel model = new StaffWageDetailModel();
            var IsAddition = StaffAccountService.CheckOtherAmountTypeIsAddtion(id ?? 0);
            return Ok(IsAddition);
        }

        public IActionResult GetWageTypeDetailById(DateTime? FromDate, DateTime? ToDate, int? StaffKey, byte? WageTypeKey)
        {
            StaffWageDetailModel model = new StaffWageDetailModel();
            model = StaffAccountService.GetWageTypeDetailById(FromDate, ToDate, StaffKey ?? 0, WageTypeKey ?? 0);
            decimal StaffOldAmount = 0;
            if (StaffKey != null)
                StaffOldAmount = selectListService.FillStaffBalanceById(StaffKey ?? 0);
            return Ok(new { model, StaffOldAmount });
        }

        #endregion


    }
}