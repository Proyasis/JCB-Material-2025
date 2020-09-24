using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.UI;
using Pros.RSM.UI.Controllers;

namespace Pros.RSM.UI.Controllers
{
    public class SiteController : BaseController
    {
        private ISiteService siteService;
        public ISelectListService selectListService;
        // SiteModel model = new SiteModel();
        public SiteController(ISiteService objSiteService,
            ISelectListService objSelectListService,
            IStaffService objStaffService,
            IToastNotification objToastNotification
            ) : base(objStaffService, objToastNotification)
        {
            this.siteService = objSiteService;
            this.selectListService = objSelectListService;
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Site, ActionCode = ActionConstants.MenuAccess)]
        [HttpGet]
        public IActionResult SiteList()
        {

            SiteModel model = new SiteModel();
            model.Customers = selectListService.FillCustomers();
            return View(model);
        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Site, ActionCode = ActionConstants.AddEdit)]
        [HttpGet]
        public IActionResult AddEditSite(int? id)
        {


            var Site = siteService.GetSiteById(id ?? 0);
            if (Site == null)
            {
                Site = new SiteModel();
            }
            Site.Customers = selectListService.FillCustomers();
            return PartialView(Site);
        }

        [HttpPost]
        public IActionResult AddEditSite(SiteModel Site)
        {

            if (ModelState.IsValid)
            {
                if (Site.RowKey == 0)
                {
                    Site = siteService.CreateSite(Site);
                }
                else
                {
                    Site = siteService.UpdateSite(Site);
                }

                if (!Site.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Site.Message);
                }
                else
                {
                    return Json(Site);
                }

                Site.Message = "";
                return PartialView(Site);
            }

            Site.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Site);

        }

        public JsonResult GetAllSite(string searchText, int CustomerKey, int page, int rows, string sidx, string sord)
        {
           
            List<SiteModel> SiteList = new List<SiteModel>();
            SiteModel model = new SiteModel();
            model.SiteName = searchText;
            model.CustomerKey = CustomerKey;
            model.PageIndex = page;
            model.PageSize = rows;
            model.SortBy = sidx;
            model.SortOrder = sord;
            SiteList = siteService.GetAllSite(model);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            long toatalRecords = model.TotalRecords;
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = SiteList
            };
            return Json(jsonData);
        }

        [HttpPost]
        public JsonResult GetSelectedSites(Int32 CustomerKey)
        {

            int page = 1, rows = 15;
            List<SiteModel> SiteList = new List<SiteModel>();
            SiteList = siteService.GetSelectedSites(CustomerKey);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = SiteList.Count();
            var totalPage = (int)Math.Ceiling((float)toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = SiteList
            };
            return Json(jsonData);

        }

        [ActionAuthenticationAttribute(MenuCode = MenuConstants.Site, ActionCode = ActionConstants.Delete)]
        [HttpPost]
        public IActionResult DeleteSite(Int32 id)
        {
            SiteModel objViewModel = new SiteModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = siteService.DeleteSite(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }
        [HttpGet]
        public JsonResult CheckSiteNameExists(string SiteName, long RowKey, long CustomerKey)
        {
            SiteModel model = new SiteModel();
            model.RowKey = RowKey;
            model.SiteName = SiteName;
            model.CustomerKey = CustomerKey;
            model = siteService.CheckSiteNameExists(model);
            return Json(model.IsSuccessful);
        }
    }
}

namespace Pros.RSM.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiteApiController : BaseApiController
    {

        private ISiteService siteService;
        public ISelectListService selectListService;

        public SiteApiController(ISiteService objSiteService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.siteService = objSiteService;
            this.selectListService = objSelectListService;
        }

        //[ValidateAntiForgeryToken]
        [HttpPost("AddEditSite")]
        public ActionResult<SiteModel> AddEditSite([FromBody]SiteModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.RowKey == 0)
                {
                    model = siteService.CreateSite(model);
                }
                else
                {
                    model = siteService.UpdateSite(model);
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

        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Site, ActionCode = ActionConstants.AddEdit)]

        [HttpGet("AddEditSite")]
        public ActionResult<SiteModel> AddEditSite(int? id)
        {
            var Site = siteService.GetSiteById(id ?? 0);
            if (Site == null)
            {
                Site = new SiteModel();
            }
            Site.Customers = selectListService.FillCustomers();
            return Site;
        }

        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Site, ActionCode = ActionConstants.Delete)]
        [HttpDelete("DeleteSite")]
        public ActionResult<SiteModel> DeleteSite(int? id)
        {
            SiteModel Site = new SiteModel();
            Site.RowKey = id ?? 0;
            Site = siteService.DeleteSite(Site);
            if (Site == null)
            {
                Site = new SiteModel();
            }
            Site.Customers = selectListService.FillCustomers();
            return Site;
        }

        //[ValidateAntiForgeryToken]
        [ActionAuthenticationApiAttribute(MenuCode = MenuConstants.Site, ActionCode = ActionConstants.MenuAccess)]

        [HttpGet("GetAllSite")]
        public JsonResult GetAllSite(string SiteName, int PageIndex, int PageSize)
        {
            SiteModel model = new SiteModel();
            model.SiteName = SiteName;
            model.PageIndex = PageIndex;
            model.PageSize = PageSize;
            var result = siteService.GetAllSite(model);
            return new JsonResult(new { results = result, total = model.TotalRecords });
        }

        //[ValidateAntiForgeryToken]
        [HttpGet("GetSelectedSite")]
        public ActionResult<List<SiteModel>> GetSelectedSite(Int32 customerKey)
        {
            return siteService.GetSelectedSites(customerKey);
        }

    }
}