using Pros.RSM.Business.Models.Resources;
using System.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class VehicleModel : BaseModel
    {
        public VehicleModel()
        {

            //VehicleSubTypes = new List<SelectListModel>();
            VehicleTypes = new List<SelectListModel>();
            RentTypes = new List<RentTypeModel>();
            IsActive = true;
        }

        public Int32 RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "VehicleName", ResourceType = typeof(UIResources))]
        public string VehicleName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "VehicleType", ResourceType = typeof(UIResources))]
        public byte VehicleTypeKey { get; set; }

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        //[Display(Name = "VehicleSubType", ResourceType = typeof(UIResources))]
        //public Int16 VehicleSubTypeKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(20, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "RegistrationNumber", ResourceType = typeof(UIResources))]
        public string RegistrationNumber { get; set; }


        public string ChassisNumber { get; set; }


        public string EngineNumber { get; set; }

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PurchaseDate", ResourceType = typeof(UIResources))]
        public DateTime? PurchaseDate { get; set; } //VP TO DO - Change the data type as Date

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "InsuranceDate", ResourceType = typeof(UIResources))]
        public DateTime? InsuranceDate { get; set; } //VP TO DO - Change the data type as Date

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "RentType", ResourceType = typeof(UIResources))]
        public byte RentTypeKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "RentAmount", ResourceType = typeof(UIResources))]
        public decimal? RentAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "InclusiveAmount", ResourceType = typeof(UIResources))]
        public decimal? RentWithGSTAmount { get; set; }
        public decimal? GSTPer { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public string VehicleCategory { get; set; }

        public string VehicleTypeName { get; set; }
        public string VehicleSubTypeName { get; set; }
        //public List<SelectListModel> VehicleSubTypes { get; set; }
        public List<SelectListModel> VehicleTypes { get; set; }
        public List<RentTypeModel> RentTypes { get; set; }
    }
}
