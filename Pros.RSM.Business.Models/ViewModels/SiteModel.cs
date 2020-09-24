
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class SiteModel : BaseModel, IPaginationModel
    {
        public SiteModel()
        {

            Customers = new List<SelectListModel>();
            IsActive = true;
        }

        public Int64 RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Remote("CheckSiteNameExists", "Site", AdditionalFields = "SiteKey,CustomerKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "SiteName", ResourceType = typeof(UIResources))]
        public string SiteName { get; set; }

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "SiteAddress", ResourceType = typeof(UIResources))]
        public string SiteAddress { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Customer", ResourceType = typeof(UIResources))]
        public Int64 CustomerKey { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public string CustomerName { get; set; }

        public List<SelectListModel> Customers { get; set; }


        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public long TotalRecords { get; set; }
    }
}
