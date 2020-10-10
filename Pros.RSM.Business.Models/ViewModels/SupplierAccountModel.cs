using FoolProof.Core;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{

    public class SupplierPaymentModel : BaseModel
    {
        public SupplierPaymentModel()
        {
            PurchaseInvoicePayments = new List<PurchaseInvoicePaymentModel>();
            SupplierRepayments = new List<SupplierRepaymentModel>();
            Staffs = new List<SelectListModel>();
        }

        public long RowKey { get; set; }
        public long? PurchaseInvoiceKey { get; set; }
        public long? SupplierKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaymentDate", ResourceType = typeof(UIResources))]
        public DateTime? PaymentDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get; set; }

        public decimal? Discount { get; set; }

        public decimal? PreviousAdvance { get; set; }
        [Display(Name = "PreviousAdvance", ResourceType = typeof(UIResources))]
        public decimal? AdvanceAdjusted { get; set; }

        public decimal? SupplierOldBalance { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "AmountPaid", ResourceType = typeof(UIResources))]
        public decimal? AmountPaid { get; set; }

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

        [Display(Name = "Reimburse", ResourceType = typeof(UIResources))]
        public bool IsSpentByStaff { get; set; }

        [RequiredIf("IsSpentByStaff", true, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "SpendBy", ResourceType = typeof(UIResources))]
        public int? SpentByStaffKey { get; set; }

        public bool IsReimbursed { get; set; }
        public List<PurchaseInvoicePaymentModel> PurchaseInvoicePayments { get; set; }
        public List<SupplierRepaymentModel> SupplierRepayments { get; set; }
        public List<SelectListModel> Staffs { get; set; }
    }

    public class PurchaseInvoicePaymentModel
    {
        public PurchaseInvoicePaymentModel()
        {

        }

        public long RowKey { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Discount", ResourceType = typeof(UIResources))]
        public decimal? Discount { get; set; }

        public DateTime? PaymentDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get { return (TotalAmount ?? 0) > (PaidAmount ?? 0) ? ((TotalAmount ?? 0) - (PaidAmount ?? 0)) : 0; } set { } }

        public long PurchaseInvoiceKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? AmountPaid { get; set; }

        public string VoucherNumber { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public bool IsOpening { get; set; }

        public bool IsSelected { get { return (AmountPaid ?? 0) > 0; } set { } }
        public bool IsEditDisabled { get; set; }
        public bool IsReadOnly { get; set; }
    }

    public class SupplierRepaymentModel
    {
        public SupplierRepaymentModel()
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
        public decimal? AmountPaid { get; set; }

        public string Remarks { get; set; }

        public DateTime? CreatedDate { get; set; }
        public int DisplayOrder { get; set; }


    }
}
