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
    public class StaffDetailsController : BaseController
    {
        private IStaffService staffService;

        public ISelectListService selectListService;


        public StaffDetailsController(IStaffService objStaffService, ISelectListService objSelectListService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.staffService = objStaffService;
            this.selectListService = objSelectListService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffDetails, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult StaffDetailsList()
        {
            StaffDetailModel model = new StaffDetailModel();
            FillDropdownLists(model);

            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffDetails, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditStaffDetails(int? id)
        {
            StaffDetailModel model = new StaffDetailModel();
            var StaffDetails = staffService.GetStaffById(id ?? 0);
            if (StaffDetails == null)
            {
                StaffDetails = new StaffDetailModel();
            }
            FillDropdownLists(StaffDetails);
            return View(StaffDetails);
        }

        [HttpPost]
        public IActionResult AddEditStaffDetails(StaffDetailModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = staffService.CreateStaff(model);
                }
                else
                {
                    model = staffService.UpdateStaff(model);
                }

                if (!model.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return Json(model);
                }
                FillDropdownLists(model);
                model.Message = "";
                return Json(model);
            }
            //foreach (ModelState state in ViewData.ModelState.Values.Where(x => x.Errors.Count > 0))
            //{
            //}
            //string messages = string.Join("; ", ModelState.Values
            //                            .SelectMany(x => x.Errors)
            //                            .Select(x => x.ErrorMessage));

            FillDropdownLists(model);
            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return Json(model);

        }

        public JsonResult GetAllStaff(String searchText, byte DesignationKey)
        {
            int page = 1, rows = 15;
            List<StaffDetailModel> StaffDetailsList = new List<StaffDetailModel>();
            StaffDetailsList = staffService.GetAllStaff(searchText, DesignationKey);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = StaffDetailsList.Count();
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = StaffDetailsList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffDetails, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaff(byte id)
        {
            StaffDetailModel objViewModel = new StaffDetailModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = staffService.DeleteStaff(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.StaffDetails, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteStaffDetailWage(byte id)
        {
            StaffDetailWageModel model = new StaffDetailWageModel();
            StaffDetailModel objViewModel = new StaffDetailModel();
            model.RowKey = id;
            try
            {
                objViewModel = staffService.DeleteStaffWage(model);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        [HttpGet]
        public JsonResult CheckStaffDetailsNameExists(string StaffName, Int32 RowKey)
        {
            StaffDetailModel model = new StaffDetailModel();
            model.RowKey = RowKey;
            model.StaffName = StaffName;
            model = staffService.CheckStaffDetailsNameExists(model);
            return Json(model.IsSuccessful);
        }

        [HttpGet]
        public JsonResult CheckLoginIdExists(string LoginId, Int32 RowKey)
        {
            StaffDetailModel model = new StaffDetailModel();
            model.RowKey = RowKey;
            model.LoginId = LoginId;
            model = staffService.CheckStaffLoginIdExists(model);
            return Json(model.IsSuccessful);
        }

        [HttpGet]
        public JsonResult CheckWageTypeExists(int WageTypeKey)
        {
            return Json(true);
        }


        private void FillDropdownLists(StaffDetailModel model)
        {

            model.Designations = selectListService.FillDesignations();
            model.SalaryTypes = selectListService.FillSalaryTypes();
            model.WageTypes = selectListService.FillWageTypes();
        }


        #region UserPermission
        [HttpGet]
        public ActionResult AddEditStaffUserPermission(int? id)
        {
            StaffUserPermissionViewModel ObjViewModel = new StaffUserPermissionViewModel();
            ObjViewModel = staffService.GetUserPermissionsById(id ?? 0);
            ObjViewModel.StaffDetailsKey = id ?? 0;
            return View(ObjViewModel);
        }

        [HttpPost]
        public ActionResult AddEditStaffUserPermission(StaffUserPermissionViewModel model)
        {
            if (ModelState.IsValid)
            {

                model = staffService.UpdateEmployeeUserPermission(model);
                if (model.Message != AppConstants.Common.SUCCESS)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return RedirectToAction("StaffDetailsList");
                }
                return View(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return View(model);

        }

        [HttpGet]
        public JsonResult GetEmployeeUserPermissionById(int id)
        {
            StaffUserPermissionViewModel EmployeeUserPermissionModel = new StaffUserPermissionViewModel();
            EmployeeUserPermissionModel = staffService.GetUserPermissionsById(id);
            var tree = new
            {
                UserPermission = EmployeeUserPermissionModel.UserPermissions.Where(row => row.ActionKey == null).OrderBy(row => new { row.MenuTypeDisplayOrder, row.DisplayOrder }).Select(row => new
                {
                    id = row.MenuKey,
                    text = row.MenuName,
                    state = new { selected = (row.IsActive ?? false) ? true : false },
                    children = EmployeeUserPermissionModel.UserPermissions.OrderBy(x => x.ActionKey).Where(x => x.MenuKey == row.MenuKey && x.ActionKey != null).Select(Y => new
                    {
                        id = "M" + Y.MenuKey + "A" + Y.ActionKey,
                        text = Y.ActionName,
                        state = new { selected = (Y.IsActive ?? false) ? true : false },
                        data = new { key = Y.RowKey, mid = Y.MenuKey, aid = Y.ActionKey }
                    })
                }).ToList()
            };

            return Json(tree);

        }

        [HttpGet]
        public JsonResult CheckUserLoginLimit(bool LoginActive, int RowKey)
        {
            bool IsSuccess = false;
            if (LoginActive)
            {
                IsSuccess = staffService.CheckUserLoginLimit(RowKey);
            }
            else
            {
                IsSuccess = true;
            }
            return Json(IsSuccess);
        }

        #endregion




    }
}