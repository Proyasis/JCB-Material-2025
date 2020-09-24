using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.UI.Controllers
{
    public abstract class BaseController : Controller
    {
        public IToastNotification _toastNotification;

        public IStaffService actionPermisionService;

        //public CITS.EduSuite.UI.Toastr Toastr { get; set; }
        public BaseController(IStaffService objStaffService, IToastNotification toastNotification)
        {
            _toastNotification = toastNotification;
            actionPermisionService = objStaffService;
        }



        public void AddToastMessage(string title, string message, ToastType toastType)
        {
            switch (toastType)
            {
                case ToastType.Success:
                    _toastNotification.AddSuccessToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;
                case ToastType.Error:
                    _toastNotification.AddErrorToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;
                case ToastType.Warning:
                    _toastNotification.AddWarningToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;
                default:
                    _toastNotification.AddInfoToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;



            }


        }
    }

    public abstract class BaseApiController : ControllerBase
    {
        public IToastNotification _toastNotification;

        public IStaffService actionPermisionService;
        public BaseApiController(IStaffService objStaffService, IToastNotification toastNotification)
        {
            _toastNotification = toastNotification;
            actionPermisionService = objStaffService;
        }

        public void AddToastMessage(string title, string message, ToastType toastType)
        {
            switch (toastType)
            {
                case ToastType.Success:
                    _toastNotification.AddSuccessToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;
                case ToastType.Error:
                    _toastNotification.AddErrorToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;
                case ToastType.Warning:
                    _toastNotification.AddWarningToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;
                default:
                    _toastNotification.AddInfoToastMessage(message, toastOptions: new ToastrOptions { Title = title });
                    break;



            }


        }
    }

    public class JavaScript : ContentResult
    {
        public JavaScript(string script)
        {
            this.Content = script;
            this.ContentType = "application/javascript";
        }
    }
}