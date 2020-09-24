using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class ExpenseTypeModel: BaseModel
    {
        public ExpenseTypeModel()
        {
            
            IsActive=true;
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
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        

    }
}
