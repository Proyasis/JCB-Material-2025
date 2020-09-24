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
    public class DesignationController : BaseController
    {
        private IDesignationService DesignationService;

        public DesignationController(IDesignationService objDesignationService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.DesignationService = objDesignationService;
        }
        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Designation, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult DesignationList()
        {
            return View();
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Designation, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditDesignation(byte? id) 
        {
            var Designation = DesignationService.GetDesignationById(id ?? 0);
            if (Designation == null)
            {
                Designation = new DesignationModel();
            }
            return PartialView(Designation);
        }

        [HttpPost]
        public IActionResult AddEditDesignation(DesignationModel Designation)
        {

            if (ModelState.IsValid)
            {
                if (Designation.RowKey == 0)
                {
                    Designation = DesignationService.CreateDesignation(Designation);
                }
                else
                {
                    Designation = DesignationService.UpdateDesignation(Designation);
                }

                if (!Designation.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Designation.Message);
                }
                else
                {
                    return Json(Designation);
                }

                Designation.Message = "";
                return PartialView(Designation);
            }

            Designation.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Designation);

        }

        public JsonResult GetAllDesignation(string searchText)
        {
            int page = 1, rows = 15;
            List<DesignationModel> DesignationList = new List<DesignationModel>();
            DesignationList = DesignationService.GetAllDesignation(searchText);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = DesignationList.Count();
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = DesignationList
            };
            return Json(jsonData);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Designation, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteDesignation(byte id)
        {
            DesignationModel objViewModel = new DesignationModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = DesignationService.DeleteDesignation(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckDesignationNameExists(string DesignationName, byte RowKey)
        {
            DesignationModel model = new DesignationModel();
            model.RowKey = RowKey;
            model.DesignationName = DesignationName;
            model = DesignationService.CheckDesignationNameExists(model);
            return Json(model.IsSuccessful);
        }

        #region DesignationPermission
        [HttpGet]
        public ActionResult AddEditDesignationPermission(byte? id)
        {
            StaffUserPermissionViewModel ObjViewModel = new StaffUserPermissionViewModel();
            ObjViewModel = DesignationService.GetDesignationPermissionsById(id ?? 0);
            ObjViewModel.DesignationKey = id ?? 0;
            return View(ObjViewModel);
        }

        [HttpPost]
        public ActionResult AddEditDesignationPermission(StaffUserPermissionViewModel model)
        {
            if (ModelState.IsValid)
            {

                model = DesignationService.UpdateDesignationUserPermission(model);
                if (model.Message != AppConstants.Common.SUCCESS)
                {
                    ModelState.AddModelError("error_msg", model.Message);
                }
                else
                {
                    return RedirectToAction("DesignationList");
                }
                return View(model);
            }

            model.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return View(model);

        }

        [HttpGet]
        public JsonResult GetEmployeeUserPermissionById(byte id)
        {
            StaffUserPermissionViewModel EmployeeUserPermissionModel = new StaffUserPermissionViewModel();
            EmployeeUserPermissionModel = DesignationService.GetDesignationPermissionsById(id);
            var tree = new
            {
                UserPermission = EmployeeUserPermissionModel.UserPermissions.Where(row => row.ActionKey == null).OrderBy(row => row.DisplayOrder).Select(row => new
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



        #endregion
    }
}