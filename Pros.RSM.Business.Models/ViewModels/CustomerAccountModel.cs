using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class CustomerPaymentModel : BaseModel
    {
        public CustomerPaymentModel()
        {

        }

        public long RowKey { get; set; }

        public long CustomerKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaymentDate", ResourceType = typeof(UIResources))]
        public DateTime? PaymentDate { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaidAmount", ResourceType = typeof(UIResources))]
        public decimal? PaidAmount { get; set; }

        [StringLength(1000, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }


        public bool IsEditDisabled { get; set; }


        public bool IsReadOnly { get; set; }

    }

    public class CustomerReceiptModel : BaseModel
    {
        public CustomerReceiptModel()
        {
            TripReceipts = new List<TripReceiptModel>();
            CustomerRepayments = new List<CustomerRepaymentModel>();
        }

        public long RowKey { get; set; }
        public long? TripKey { get; set; }
        public long? CustomerKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "ReceiptDate", ResourceType = typeof(UIResources))]
        public DateTime? ReceiptDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get; set; }

        public decimal? Discount { get; set; }

        public decimal? PreviousAdvance { get; set; }
        [Display(Name = "PreviousAdvance", ResourceType = typeof(UIResources))]
        public decimal? AdvanceAdjusted { get; set; }

        public decimal? CustomerOldBalance { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "AmountReceived", ResourceType = typeof(UIResources))]
        public decimal? AmountReceived { get; set; }

        [Display(Name = "Balance", ResourceType = typeof(UIResources))]
        public decimal? BalanceAmount { get; set; }

        [Display(Name = "Advance", ResourceType = typeof(UIResources))]
        public decimal? AdvanceAmount { get; set; }

        [StringLength(1000, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }

        public bool IsDeductionAutomatic { get; set; }

        public bool IsEditDisabled { get; set; }

        public bool IsReadOnly { get; set; }

        public List<TripReceiptModel> TripReceipts { get; set; }
        public List<CustomerRepaymentModel> CustomerRepayments { get; set; }
    }

    public class TripReceiptModel
    {
        public TripReceiptModel()
        {

        }

        public long RowKey { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Discount", ResourceType = typeof(UIResources))]
        public decimal? Discount { get; set; }

        public DateTime? ReceiptDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get { return (TotalAmount ?? 0) > (PaidAmount ?? 0) ? ((TotalAmount ?? 0) - (PaidAmount ?? 0)) : 0; } set { } }

        public long TripKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? AmountReceived { get; set; }

        public string TripNumber { get; set; }

        public DateTime? TripDate { get; set; }

        public bool IsOpening { get; set; }

        public bool IsSelected { get { return (AmountReceived ?? 0) > 0; } set { } }
        public bool IsEditDisabled { get; set; }
        public bool IsReadOnly { get; set; }
    }

    public class CustomerRepaymentModel
    {
        public CustomerRepaymentModel()
        {

        }

        public long RowKey { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }

        public DateTime? PaymentDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get { return (TotalAmount ?? 0) - (PaidAmount ?? 0); } set { } }

        public long? AdvanceKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? AmountReceived { get; set; }

        public string Remarks { get; set; }

        public DateTime? CreatedDate { get; set; }
        public int DisplayOrder { get; set; }


    }
}
