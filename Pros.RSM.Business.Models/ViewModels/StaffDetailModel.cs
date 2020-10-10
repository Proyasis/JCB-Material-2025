using FoolProof.Core;
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class StaffDetailModel : BaseModel, IPaginationModel
    {
        public StaffDetailModel()
        {
            //Status
            Roles = new List<SelectListModel>();
            Designations = new List<SelectListModel>();
            IsActive = true;
            SalaryTypes = new List<SelectListModel>();
            WageTypes = new List<WageTypeModel>();
            StaffDetailWages = new List<StaffDetailWageModel>();
        }

        public Int32 RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string CompanyName { get; set; }

        [RegularExpression(@"^\d{0,10}(\.\d{1,2})?$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        public decimal? MonthlySalary { get; set; }

        [RequiredIf("LoginActive", true, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^[0-9a-zA-Z,()&-/^\S]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Remote("CheckLoginIdExists", "StaffDetails", AdditionalFields = "RowKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "LoginId", ResourceType = typeof(UIResources))]
        public string LoginId { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^[0-9 a-zA-Z ,()&-/]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "StaffName", ResourceType = typeof(UIResources))]
        public string StaffName { get; set; }


        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "EmailAddress", ResourceType = typeof(UIResources))]
        public string EmailAddress { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(20, MinimumLength = 10, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^[0-9]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "PhoneNo", ResourceType = typeof(UIResources))]
        public string Phone1 { get; set; }

        [StringLength(20, MinimumLength = 10, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [RegularExpression(@"^[0-9]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "PhoneNo2", ResourceType = typeof(UIResources))]
        public string Phone2 { get; set; }

        // VP TO DO -- Is it required?       public HttpPostedFileBase StaffDetailImageFile { get; set; }

        public string DefaultImageUrl { get; set; }

        // [StringLength (250,ErrorMessageResourceType=typeof(ModelResources),ErrorMessageResourceName="ImageLengthErrorMessage")]
        public string Image { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Designation", ResourceType = typeof(UIResources))]
        public byte? DesignationKey { get; set; }


        public string DesignationName { get; set; }


        //[StringLength(18, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "PasswordLengthErrorMessage")]
        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "PasswordRequired")]
        //[RegularExpression(@"^[0-9 a-zA-Z ,()&-/]+$", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "PasswordExpressionErrorMessage")]
        public string Password { get; set; }//varbinary(300)

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        public byte? Gender { get; set; }
        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "GenderRequired")]
        //public bool Gender { get; set; }


        [StringLength(500, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "PermamentAddress", ResourceType = typeof(UIResources))]
        public string PermanentAddress { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "PresentAddress", ResourceType = typeof(UIResources))]
        public string PresentAddress { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "SalaryType", ResourceType = typeof(UIResources))]
        public byte SalaryTypeKey { get; set; }
        public string SalaryTypeName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "WageType", ResourceType = typeof(UIResources))]
        public byte WageTypeKey { get; set; }
        public string WageTypeName { get; set; }

        [RequiredIf("SalaryTypeKey", DbConstants.SalaryType.Salary, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "BasicSalary", ResourceType = typeof(UIResources))]
        public decimal? SalaryAmount { get; set; }
        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        //[RequiredIf("RoleKey", DbConstants.Designation.Driver, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "MaterialTypeRequired")]
        public short? RoleKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "IsActive", ResourceType = typeof(UIResources))]
        public bool IsActive { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Remote("CheckUserLoginLimit", "StaffDetails", AdditionalFields = "RowKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "UserLimitExceedsErrorMessage")]
        [Display(Name = "LoginActive", ResourceType = typeof(UIResources))]
        public bool LoginActive { get; set; }

        public bool IsGSTIN { get; set; }

        public string RoleName { get; set; }
        public List<SelectListModel> Roles { get; set; }
        public List<SelectListModel> Designations { get; set; }
        public List<SelectListModel> SalaryTypes { get; set; }
        public List<WageTypeModel> WageTypes { get; set; }
        public List<StaffDetailWageModel> StaffDetailWages { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2Signed, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2SignedErrorMessage")]
        [Display(Name = "OpeningBalance", ResourceType = typeof(UIResources))]
        public decimal? OpeningBalance { get; set; }

        public decimal? ClosingBalance { get; set; }
        public byte FilterTypeKey { get; set; }
        [Display(Name = "FromDate", ResourceType = typeof(UIResources))]
        public DateTime? FromDate { get; set; }
        [Display(Name = "ToDate", ResourceType = typeof(UIResources))]
        public DateTime? ToDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalReceivedAmount { get; set; }
        public decimal? TotalPaidAmount { get; set; }
        public decimal? TotalBalanceAmount
        {
            get
            {
                return (TotalAmount ?? 0) + (TotalPaidAmount ?? 0) - (TotalReceivedAmount ?? 0);
            }
            set { }
        }

        public long TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public bool isBalanceDue { get; set; }
        public bool PeriodOnly { get; set; }

        #region GetBranch
        public int UserKey { get; set; }
        #endregion
    }
    public class StaffDetailWageModel
    {
        public StaffDetailWageModel()
        {
        }
        public long RowKey { get; set; }

        [RequiredIf("SalaryTypeKey", DbConstants.SalaryType.Wage, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Remote("CheckWageTypeExists", "StaffDetails", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "WageType", ResourceType = typeof(UIResources))]
        public byte? WageTypeKey { get; set; }
        public string WageTypeName { get; set; }

        public byte SalaryTypeKey { get; set; }

        [RequiredIf("SalaryTypeKey", DbConstants.SalaryType.Wage, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? WageAmount { get; set; }



    }
    public class StaffUserPermissionViewModel : BaseModel
    {
        public StaffUserPermissionViewModel()
        {
            UserPermissions = new List<UserPermissionViewModel>();
            Actions = new List<SelectListModel>();
            Menus = new List<SelectListModel>();
        }


        public string BranchAccess { get; set; }
        public string CountryAccess { get; set; }

        public int StaffDetailsKey { get; set; }
        public byte DesignationKey { get; set; }
        public List<SelectListModel> Actions { get; set; }
        public List<SelectListModel> Menus { get; set; }
        public List<UserPermissionViewModel> UserPermissions { get; set; }
    }
    public class UserPermissionViewModel : BaseModel
    {
        public long? RowKey { get; set; }
        public int? MenuKey { get; set; }
        public string MenuName { get; set; }
        public string MenuCode { get; set; }

        public short? ActionKey { get; set; }
        public string ActionName { get; set; }
        public string ActionCode { get; set; }

        public string MenuControllerName { get; set; }
        public string MenuActionName { get; set; }

        public string MenuOptionalParam { get; set; }
        public bool? IsActive { get; set; }

        public long DisplayOrder { get; set; }
        public short MenuTypeDisplayOrder { get; set; }
    }

}
