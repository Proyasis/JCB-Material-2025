using FoolProof.Core;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class VehicleRentModel : BaseModel
    {
        public VehicleRentModel()
        {
            Customers = new List<SelectListModel>();
            VehicleTypes = new List<SelectListModel>();
            Vehicles = new List<SelectListModel>();
            VehicleRentDetails = new List<VehicleRentDetailModel>();

        }
        public long RowKey { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "VehicleType", ResourceType = typeof(UIResources))]
        public byte VehicleTypeKey { get; set; }
        public string VehicleTypeName { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Vehicle", ResourceType = typeof(UIResources))]
        public int? VehicleKey { get; set; }
        public string VehicleName { get; set; }

        [Display(Name = "Customer", ResourceType = typeof(UIResources))]
        public long? CustomerKey { get; set; }
        public string CustomerName { get; set; }
        public string RentTypeUnitName { get; set; }

        public List<SelectListModel> Customers { get; set; }
        public List<SelectListModel> Vehicles { get; set; }
        public List<SelectListModel> VehicleTypes { get; set; }
        public List<VehicleRentDetailModel> VehicleRentDetails { get; set; }
    }

    public class VehicleRentDetailModel
    {
        public VehicleRentDetailModel()
        {
         
        }
        public long RowKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "FromRange", ResourceType = typeof(UIResources))]
        public decimal FromRange { get; set; }

        [GreaterThanOrEqualTo("FromRange", PassOnNull = true, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LessThanOrEqualToErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "ToRange", ResourceType = typeof(UIResources))]
        public decimal? ToRange { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "RentAmount", ResourceType = typeof(UIResources))]
        public decimal? RentAmount { get; set; }

     
        public bool IsMinimum { get; set; }
    }
}
