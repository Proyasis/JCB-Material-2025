using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NToastNotify;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Pros.RSM.UI.Controllers
{

    public class CompanyController : BaseController
    {
        private ICompanyService CompanyService;
        public ISelectListService selectListService;

        public CompanyController(ICompanyService objCompanyService, ISelectListService objSelectListService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.CompanyService = objCompanyService;
            this.selectListService = objSelectListService;
        }

        [HttpGet]
        public IActionResult CompanyList()
        {
            if (DbConstants.User.UserKey != DbConstants.AdminUserKey)
            {
                this.AddToastMessage(UIResources.AccessDenied, string.Format(UIResources.ActionPermisionMessage, ActionConstants.MenuAccess, MenuConstants.Company), ToastType.Error);

                if (this.HttpContext.Request.Headers["Referer"].FirstOrDefault() != null)
                {
                    return new RedirectResult(this.HttpContext.Request.Headers["Referer"].ToString(), false);

                }
                else
                {
                    return new EmptyResult();
                }
            }
            return View();
        }

        [HttpGet]
        public IActionResult AddEditCompany(byte? id)
        {
            var Company = CompanyService.GetCompanyById(id ?? 0);
            if (Company == null)
            {
                Company = new CompanyModel();
            }
            Company.States = selectListService.FillStates();
            return PartialView(Company);
        }

        [HttpPost]
        public IActionResult AddEditCompany(CompanyModel Company)
        {

            if (ModelState.IsValid)
            {
                if (Company.RowKey == 0)
                {
                    Company = CompanyService.CreateCompany(Company);
                }
                else
                {
                    Company = CompanyService.UpdateCompany(Company);
                }

                if (!Company.IsSuccessful)
                {
                    ModelState.AddModelError("error_msg", Company.Message);
                }
                else
                {
                    return Json(Company);
                }

                Company.Message = "";
                Company.States = selectListService.FillStates();
                return PartialView(Company);
            }
            Company.States = selectListService.FillStates();
            Company.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            return PartialView(Company);

        }

        public JsonResult GetAllCompany(string searchText)
        {
            int page = 1, rows = 15;
            List<CompanyModel> CompanyList = new List<CompanyModel>();
            CompanyList = CompanyService.GetAllCompany(searchText);
            int pageIndex = Convert.ToInt32(page) - 1;
            int pageSize = rows;
            int toatalRecords = CompanyList.Count();
            var totalPage = (int)Math.Ceiling(toatalRecords / (float)rows);

            var jsonData = new
            {
                total = totalPage,
                page,
                records = toatalRecords,
                rows = CompanyList
            };
            return Json(jsonData);
        }


        [HttpGet]
        public IActionResult AddEditActivation(short id)
        {
            CompanyModel model = new CompanyModel();
            model = CompanyService.GetCompanyById(id);
            model.ExpiryDate = GetExpiryDate(model.ActivationKey);
            return PartialView(model);
        }

        [HttpPost]
        public IActionResult AddEditActivation(CompanyModel Company)
        {


            Company.IsSuccessful = Activate(Company);
            if (!Company.IsSuccessful)
            {
                Company.Message = UIResources.Failed;
                ModelState.AddModelError("error_msg", Company.Message);
            }
            else
            {
                Company.Message = UIResources.Success;
                return Json(Company);
            }


            return PartialView(Company);


        }

        [HttpPost]
        public IActionResult DeleteCompany(byte id)
        {
            CompanyModel objViewModel = new CompanyModel();

            objViewModel.RowKey = id;
            try
            {
                objViewModel = CompanyService.DeleteCompany(objViewModel);
            }
            catch (Exception)
            {
                objViewModel.Message = RSMResourceManager.GetApplicationString(AppConstants.Common.FAILED);
            }
            return Json(objViewModel);
        }

        private DateTime? GetExpiryDate(string ActivationKey)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(AppSettings.ActivationAPI);
            var myContent = JsonConvert.SerializeObject(new { ActivationKey });
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            // Add an Accept header for JSON format.    
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            // List all Names.    
            HttpResponseMessage response = client.GetAsync(string.Format("api/Application/GetExpiryDate?key={0}", ActivationKey)).Result;  // Blocking call!    
            if (response.IsSuccessStatusCode)
            {
                DateTime? ExpiryDate = response.Content.ReadAsAsync<DateTime?>().Result;
                return ExpiryDate;

            }
            else
            {
                Console.WriteLine("{0} ({1})", (int)response.StatusCode, response.ReasonPhrase);
            }
            return null;
        }
        private bool Activate(CompanyModel model)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(AppSettings.ActivationAPI);
            string ActivationData = JsonConvert.SerializeObject(new { CompanyKey = model.RowKey });
            var myContent = JsonConvert.SerializeObject(new { model.ActivationKey, ActivationData, Duration = model.ActivationDuration });
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            // Add an Accept header for JSON format.    
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            // List all Names.    
            HttpResponseMessage response = client.PostAsync("api/Application/Activate", byteContent).Result;    // Blocking call!    
            if (response.IsSuccessStatusCode)
            {
                bool IsSuccess = response.Content.ReadAsAsync<bool>().Result;
                return IsSuccess;

            }
            else
            {
                Console.WriteLine("{0} ({1})", (int)response.StatusCode, response.ReasonPhrase);
            }
            return false;
        }

    }


}