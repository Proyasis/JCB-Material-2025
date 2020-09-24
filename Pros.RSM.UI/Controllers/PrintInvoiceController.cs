
using Microsoft.AspNetCore.Mvc;
using NToastNotify;
using Pros.RSM.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Pros.RSM.UI.Controllers
{
    public class PrintInvoiceController : BaseController
    {
        private IPrintInvoiceService printInvoiceService;

        public PrintInvoiceController(IPrintInvoiceService objPrintInvoiceService, IStaffService objStaffService, IToastNotification objToastNotification) : base(objStaffService, objToastNotification)
        {
            this.printInvoiceService = objPrintInvoiceService;

        }


        [HttpGet]
        public string PrintInvoice(long Id, int PrintType)
        {

            var resultString = printInvoiceService.GetPrintInvoice(Id, PrintType, null);

            return resultString;
        }


    }
}