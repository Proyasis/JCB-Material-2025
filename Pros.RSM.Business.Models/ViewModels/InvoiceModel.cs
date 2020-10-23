using FoolProof.Core;
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class InvoiceModel : BaseModel
    {
        public InvoiceModel()
        {
            InvoiceDetails = new List<InvoiceDetailModel>();
            Customers = new List<SelectListModel>();
            Trips = new List<SelectListModel>();
        }
        public long RowKey { get; set; }

        [Display(Name = "InvoiceNumber", ResourceType = typeof(UIResources))]
        public string InvoiceNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "InvoiceDate", ResourceType = typeof(UIResources))]
        public DateTime? InvoiceDate { get; set; }

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Customer", ResourceType = typeof(UIResources))]
        public long? CustomerKey { get; set; }
        public string CustomerName { get; set; }

        public long SerialNumber { get; set; }

        public int ItemCount { get; set; }
        public List<InvoiceDetailModel> InvoiceDetails { get; set; }
        public List<SelectListModel> Customers { get; set; }

        public List<SelectListModel> Trips { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public long TotalRecords { get; set; }
    }

    public class InvoiceDetailModel
    {

        public long RowKey { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Remote("CheckTripExists", "Invoice", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]

        [Display(Name = "Trip", ResourceType = typeof(UIResources))]
        public long TripKey { get; set; }
        [Display(Name = "Date", ResourceType = typeof(UIResources))]
        public DateTime? TripDate { get; set; }
        [Display(Name = "TaxableAmount", ResourceType = typeof(UIResources))]
        public decimal? TaxableAmount { get; set; }
        [Display(Name = "GSTAmount", ResourceType = typeof(UIResources))]
        public decimal? GSTAmount { get; set; }
      
    }
}
