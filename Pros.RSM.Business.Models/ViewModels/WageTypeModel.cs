using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class WageTypeModel : BaseModel
    {

        public WageTypeModel()
        {
        }

        public byte RowKey { get; set; }

        public string WageTypeCode { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        //[Display(Name = "WageTypeName", ResourceType = typeof(UIResources))]
        public string WageTypeName { get; set; }
        public bool IsActive { get; set; }
        public bool IsActiveText { get; set; }
    }
}
