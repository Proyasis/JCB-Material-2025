
using FoolProof.Core;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class ExpenseModel : BaseModel, IPaginationModel
    {
        public ExpenseModel()
        {
            SpentByStaffs = new List<SelectListModel>();
            ExpenseTypes = new List<SelectListModel>();
            Vehicles = new List<SelectListModel>();
        }

        public long RowKey { get; set; }

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        //[StringLength(100, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        //[Display(Name = "ExpenseName", ResourceType = typeof(UIResources))]
        public string ExpenseName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "ExpenseDate", ResourceType = typeof(UIResources))]
        public DateTime? ExpenseDate { get; set; } //VP TO DO - Change the data type as Date

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "ExpenseType", ResourceType = typeof(UIResources))]
        public int ExpenseTypeKey { get; set; }

        [RequiredIfTrue("IsVehicleExpense", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Vehicle", ResourceType = typeof(UIResources))]
        public int? VehicleKey { get; set; }
        public string VehicleName { get; set; }

        [Display(Name = "Reimburse", ResourceType = typeof(UIResources))]
        public bool IsSpentByStaff { get; set; }
        public bool IsVehicleExpense { get; set; }

        [Display(Name = "SpendBy", ResourceType = typeof(UIResources))]
        public Int32 SpentByStaffKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "ExpenseAmount", ResourceType = typeof(UIResources))]
        public decimal? Amount { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }
        public string ExpenseTypeName { get; set; }
        public string SpentByStaffName { get; set; }

        public int? HideStaffKey { get; set; }
        public int DisplayOrder { get; set; }
        public decimal? StaffBatta { get; set; }
        public string CreatedBy { get; set; }
        public long? TripKey { get; set; }
        public bool IsReimbursed { get; set; }
        public List<SelectListModel> SpentByStaffs { get; set; }
        public List<SelectListModel> ExpenseTypes { get; set; }
        public List<SelectListModel> Vehicles { get; set; }
        public string StaffName { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public long TotalRecords { get; set; }
    }
}
