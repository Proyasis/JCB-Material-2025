using FoolProof.Core;
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class LoginModel : BaseModel
    {
        public LoginModel()
        {
            UserPrincipalData = new RSMPrincipalData();
        }
        public int StaffDetailsKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(255, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "UserName", ResourceType = typeof(UIResources))]
        public string LoginUserName { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(200, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Password", ResourceType = typeof(UIResources))]
        public string LoginPassword { get; set; }

        public bool LoginSuccess { get; set; }

        public bool NeedsPasswordChange { get; set; }

        public RSMPrincipalData UserPrincipalData { get; set; }

        public StaffDetailModel User { get; set; }

        public bool FailedLogin { get; set; }
        public bool IsExpired { get; set; }

        public string TopContent { get; set; }

        public string BottomContent { get; set; }

        public bool DisplayMobileLinks { get; set; }

        public string ReturnUrl { get; set; }

        public string TimeZoneTime { get; set; }



        public bool IsActive { get; set; }
    }

    public class ActivationModel : BaseModel
    {
        public ActivationModel()
        {

        }
        public int StaffDetailsKey { get; set; }

        [RequiredIfEmpty("ActivationURL", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "ActivationKey", ResourceType = typeof(UIResources))]
        public string ActivationKey { get; set; }


        [RequiredIfEmpty("ActivationKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "ActivationURL", ResourceType = typeof(UIResources))]
        public string ActivationURL { get; set; }

    }
    public class ChangePasswordModel : BaseModel
    {
        public int UserKey { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(200, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "OldPassword")]
        [Remote("CheckPasswordExists", "Login", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "CheckPasswordExistsErrorMessage")]
        public string OldPassword { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(200, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "NewPassword")]
        public string NewPassword { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(200, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [CompareAttribute("NewPassword", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "CheckPasswordMatchErrorMessage")]
        [Display(Name = "ConfirmPassword")]
        public string ConfirmPassword { get; set; }
    }

}
