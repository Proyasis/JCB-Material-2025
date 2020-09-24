using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class OtherAmountTypeModel : BaseModel
    {
        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "OtherAmountName", ResourceType = typeof(UIResources))]
        public string OtherAmountTypeName { get; set; }
        [Display(Name = "CalculationType", ResourceType = typeof(UIResources))]
        public bool IsAddition { get; set; }
        public bool IsActive { get; set; }
        public bool IsActiveText { get; set; }
    }
}
