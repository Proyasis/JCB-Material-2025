
using FoolProof.Core;
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class CustomerModel : BaseModel, IPaginationModel
    {
        public CustomerModel()
        {

            CustomerTypes = new List<SelectListModel>();
            States = new List<SelectListModel>();
            Customers = new List<SelectListModel>();
            Vehicles = new List<SelectListModel>();
            Sites = new List<SelectListModel>();
            IsActive = true;
        }

        public Int64 RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "CustomerName", ResourceType = typeof(UIResources))]
        public string CustomerName { get; set; }

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.MobileNumber, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "PhoneNumberExpressionErrorMessage")]
        [Remote("CheckMobileNumberExists", "Customer", AdditionalFields = "RowKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "CustomerPhone", ResourceType = typeof(UIResources))]
        public string MobileNumber { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "CustomerAddress", ResourceType = typeof(UIResources))]
        public string ContactAddress { get; set; }

        [RequiredIfTrue("IsGSTIN", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "State", ResourceType = typeof(UIResources))]
        public byte? StateKey { get; set; }
        public string StateName { get; set; }

        [RegularExpression(RegularExpressionConstants.GSTIN, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "GSTINUIN", ResourceType = typeof(UIResources))]
        public string GSTINNumber { get; set; }

        public byte CustomerTypeKey { get; set; }
        public bool IsActive { get; set; }
        [RegularExpression(RegularExpressionConstants.Decimal2Signed, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2SignedErrorMessage")]
        [Display(Name = "OpeningBalance", ResourceType = typeof(UIResources))]
        public decimal? OpeningBalance { get; set; }

        public decimal? ClosingBalance { get; set; }

        public bool IsGSTIN { get { return DbConstants.User.IsGSTIN; } set { } }

        public byte FilterTypeKey { get; set; }
        [Display(Name = "FromDate", ResourceType = typeof(UIResources))]
        public DateTime? FromDate { get; set; }
        [Display(Name = "ToDate", ResourceType = typeof(UIResources))]
        public DateTime? ToDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalReceivedAmount { get; set; }
        public decimal? TotalPaidAmount { get; set; }
        public decimal? TotalDiscount { get; set; }
        public decimal? TotalBalanceAmount
        {
            get
            {
                return (TotalAmount ?? 0) + (TotalPaidAmount ?? 0) - (TotalReceivedAmount ?? 0) - (TotalDiscount ?? 0);
            }
            set { }
        }

        public long TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }

        public string Sitekey { get; set; }
        public bool isBalanceDue { get; set; }
        public bool PeriodOnly { get; set; }
        public long? CustomerKey { get; set; }
        public DateTime? CreatedDate { get; set; }
        [Display(Name = "Site", ResourceType = typeof(UIResources))]
        public Int64? SiteKey { get; set; }

        public List<SelectListModel> CustomerTypes { get; set; }
        public List<SelectListModel> States { get; set; }

        //PN Add for Vehicle Filter
        public int? VehicleKey { get; set; }
        //public string VehicleName { get; set; }
  
        public List<SelectListModel> Vehicles { get; set; }
        public List<SelectListModel> Customers { get; set; }
        public List<SelectListModel> Sites { get; set; }
    }
}
