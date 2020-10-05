using FoolProof.Core;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class DailyCollectionModel : BaseModel
    {
        public DailyCollectionModel()
        {

            DailyCollectionDetails = new List<DailyCollectionDetailModel>();
            Staffs = new List<SelectListModel>();
            Customers = new List<SelectListModel>();
            DailyCollectionExpenses = new List<DailyCollectionExpenseModel>();
        }
        public long RowKey { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Staff", ResourceType = typeof(UIResources))]
        public int StaffKey { get; set; }

        [Display(Name = "Staff", ResourceType = typeof(UIResources))]
        public string StaffName { get; set; }
        public int StaffUserKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Date", ResourceType = typeof(UIResources))]
        public DateTime? CollectionDate { get; set; }

        [Display(Name = "TotalAmount", ResourceType = typeof(UIResources))]
        [GreaterThanOrEqualTo("ExpenseAmount", PassOnNull = true, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "GreaterThanOrEqualToErrorMessage")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "AmountReceived", ResourceType = typeof(UIResources))]
        public decimal? Amount { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "ExpenseAmount", ResourceType = typeof(UIResources))]
        public decimal? ExpenseAmount { get; set; }

        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]

        public string Remarks { get; set; }

        public List<DailyCollectionDetailModel> DailyCollectionDetails { get; set; }

        public List<DailyCollectionExpenseModel> DailyCollectionExpenses { get; set; }
        public List<SelectListModel> Staffs { get; set; }
        public List<SelectListModel> Customers { get; set; }
        public byte Type { get; set; }
        public long? CustomerKey { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public long TotalRecords { get; set; }
    }

    public class DailyCollectionDetailModel
    {
        public DailyCollectionDetailModel()
        {

        }
        public long RowKey { get; set; }


    


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Receipt", ResourceType = typeof(UIResources))]
        public long ReceiptKey { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public string CustomerName { get; set; }

        public decimal? ReceiptAmount { get; set; }
        public decimal? TotalAmount { get { return (ReceiptAmount ?? 0) - (AmountCollected ?? 0); } set { } }

        public decimal? BattaAmount { get; set; }


        [RequiredIfTrue("IsSelected", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "AmountReceived", ResourceType = typeof(UIResources))]
        public decimal? AmountReceived { get; set; }
        public decimal? AmountCollected { get; set; }


        public decimal? BalanceAmount { get { return (TotalAmount ?? 0) - (BattaAmount ?? 0) - (AmountReceived ?? 0); } set { } }

        public bool IsSelected { get; set; }



    }

    public class DailyCollectionExpenseModel
    {
        public long RowKey { get; set; }

        public DateTime? ExpenseDate { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Expense", ResourceType = typeof(UIResources))]
        public long ExpenseKey { get; set; }
        public string ExpenseName { get; set; }
        public decimal? Amount { get; set; }
        public bool IsPayment { get; set; }

        public bool IsSelected { get; set; }

    }
}
