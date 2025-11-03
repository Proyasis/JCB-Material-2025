using Pros.RSM.Business.Models.Resources;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class VehicleTypeModel: BaseModel
    {
        public VehicleTypeModel()
        {
            
            IsActive=true;
            GSTMasters = new List<SelectListModel>();
        }

        public byte RowKey { get; set; }

        public short? CompanyKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "VehicleTypeName", ResourceType = typeof(UIResources))]
        public string VehicleTypeName { get; set; }
        [Display(Name = "IsActive", ResourceType = typeof(UIResources))]
        public bool IsActive { get; set; }
        [Display(Name = "GST", ResourceType = typeof(UIResources))]
        public long? GSTMasterKey { get; set; }
        public string GSTMasterName { get; set; }

     
        public string VehicleCategory { get; set; }

        [Display(Name = "ShowMeterReading", ResourceType = typeof(UIResources))]
        public bool ShowMeterReading { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public List<SelectListModel> GSTMasters { get; set; }

    }
}
