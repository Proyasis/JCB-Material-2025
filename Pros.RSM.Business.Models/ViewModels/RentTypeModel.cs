
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class RentTypeModel : BaseModel
    {
        public RentTypeModel()
        {
        }

        public byte RowKey { get; set; }

        public string RentTypeCode { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "RentTypeName", ResourceType = typeof(UIResources))]
        public string RentTypeName { get; set; }
        public bool IsActive { get; set; }
        public bool IsActiveText { get; set; }
      

    }
}
