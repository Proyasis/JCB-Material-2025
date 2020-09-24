
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class VehicleSubTypeModel : BaseModel
    {
        public VehicleSubTypeModel()
        {
            
            VehicleTypes = new List<SelectListModel>();
            IsActive=true;
        }

        public Int16 RowKey { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "VehicleSubTypeName", ResourceType = typeof(UIResources))]
        public string VehicleSubTypeName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "VehicleType", ResourceType = typeof(UIResources))]
        public byte VehicleTypeKey { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public List<SelectListModel> VehicleTypes { get; set; }

    }
}
