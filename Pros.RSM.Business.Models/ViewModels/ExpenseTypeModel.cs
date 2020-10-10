using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class ExpenseTypeModel : BaseModel
    {
        public ExpenseTypeModel()
        {
            GSTMasters = new List<SelectListModel>();
            UnitOfMeasures = new List<UnitOfMeasureModel>();

            IsActive = true;
        }

        public int RowKey { get; set; }

        public short? CompanyKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "ExpenseTypeName", ResourceType = typeof(UIResources))]
        public string ExpenseTypeName { get; set; }

        [Display(Name = "IsActive", ResourceType = typeof(UIResources))]
        public bool IsActive { get; set; }
        [Display(Name = "IsVehicleExpense", ResourceType = typeof(UIResources))]
        public bool IsVehicleExpense { get; set; }

        [Display(Name = "HSNSACCode", ResourceType = typeof(UIResources))]
        public long? GSTMasterKey { get; set; }
        public string GSTMasterName { get; set; }

        [Display(Name = "DefaultUnit", ResourceType = typeof(UIResources))]
        public byte? DefaultUnitKey { get; set; }

        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public List<SelectListModel> GSTMasters { get; set; }
        public List<UnitOfMeasureModel> UnitOfMeasures { get; set; }

    }
}
