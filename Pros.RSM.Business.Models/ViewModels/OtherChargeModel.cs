using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class OtherChargeModel : BaseModel
    {
        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "OtherChargeName", ResourceType = typeof(UIResources))]
        public string OtherChargeName { get; set; }

        [Display(Name = "IsVehicleCharge", ResourceType = typeof(UIResources))]
        public bool IsVehicleCharge { get; set; }
        public bool IsActive { get; set; }
        public bool IsActiveText { get; set; }
    }
}
