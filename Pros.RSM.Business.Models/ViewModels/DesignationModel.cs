using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class DesignationModel : BaseModel
    {
        public DesignationModel()
        {


            IsActive = true;
        }

        public Int32 RowKey { get; set; }
        public short? CompanyKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "DesignationName", ResourceType = typeof(UIResources))]
        public string DesignationName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
    }

}
