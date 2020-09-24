using FoolProof.Core;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class CompanyModel : BaseModel
    {
        public CompanyModel()
        {

            States = new List<SelectListModel>();
            IsActive = true;
        }
        public short RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "CompanyName", ResourceType = typeof(UIResources))]
        public string CompanyName { get; set; }
        public bool IsActive { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Address", ResourceType = typeof(UIResources))]
        public string Address { get; set; }

        [StringLength(20, MinimumLength = 10, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^[0-9]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "PhoneNo", ResourceType = typeof(UIResources))]
        public string PhoneNumber1 { get; set; }

        [StringLength(20, MinimumLength = 10, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^[0-9]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "PhoneNo2", ResourceType = typeof(UIResources))]
        public string PhoneNumber2 { get; set; }

        [RegularExpression(RegularExpressionConstants.EmailAddress, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "EmailAddress", ResourceType = typeof(UIResources))]
        public string EmailId { get; set; }
        [RegularExpression(RegularExpressionConstants.Website, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "Website", ResourceType = typeof(UIResources))]
        public string WebSite { get; set; }
        public string CompanyLogo { get; set; }

        [RegularExpression(RegularExpressionConstants.GSTIN, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "GSTINUIN", ResourceType = typeof(UIResources))]
        public string GSTINNumber { get; set; }

        [RequiredIfNot("GSTINNumber", null, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "State", ResourceType = typeof(UIResources))]
        public byte? StateKey { get; set; }
        public string StateName { get; set; }

        [RegularExpression(RegularExpressionConstants.Integer, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "IntegerErrorMessage")]
        [Display(Name = "BaseWorkingDays", ResourceType = typeof(UIResources))]
        public decimal? BaseWorkingDays { get; set; }
        [RegularExpression(RegularExpressionConstants.Decimal2Signed, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2SignedErrorMessage")]
        [Display(Name = "OpeningBalance", ResourceType = typeof(UIResources))]
        public decimal? OpeningBalance { get; set; }

        [Display(Name = "ActivationKey", ResourceType = typeof(UIResources))]
        public string ActivationKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^[0-9a-zA-Z,()&-/^\S]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "LoginId", ResourceType = typeof(UIResources))]
        public string LoginId { get; set; }

        [RegularExpression(RegularExpressionConstants.Integer, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "IntegerErrorMessage")]
        [Display(Name = "Duration", ResourceType = typeof(UIResources))]
        public int? ActivationDuration { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public List<SelectListModel> States { get; set; }
    }
}
