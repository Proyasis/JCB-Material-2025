using FoolProof.Core;
using Pros.RSM.Business.Models.Resources;
using System;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class PurchaseInvoiceModel : BaseModel
    {
        public long RowKey { get; set; }

        [Display(Name = "InvoiceNumber", ResourceType = typeof(UIResources))]
        public string InvoiceNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "InvoiceDate", ResourceType = typeof(UIResources))]
        public DateTime? InvoiceDate { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "SupplierType", ResourceType = typeof(UIResources))]
        public byte SupplierTypeKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = " Supplier", ResourceType = typeof(UIResources))]
        public long? SupplierKey { get; set; }

        [Display(Name = "CustomerName", ResourceType = typeof(UIResources))]
        public string SupplierName { get; set; }

        [Display(Name = "PhoneNo", ResourceType = typeof(UIResources))]
        public string SupplierPhone { get; set; }

        [Display(Name = "Address", ResourceType = typeof(UIResources))]
        public string SupplierAddress { get; set; }
        public bool IsRegistered { get; set; }

        [RequiredIfTrue("IsGSTIN", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "State", ResourceType = typeof(UIResources))]
        public string SupplierStateKey { get; set; }

        [RegularExpression(RegularExpressionConstants.GSTIN, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "GSTINUIN", ResourceType = typeof(UIResources))]
        public string GSTINNumber { get; set; }

        [Display(Name = "TotalAmount", ResourceType = typeof(UIResources))]
        public decimal? TotalAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Discount", ResourceType = typeof(UIResources))]
        public decimal? Discount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2Signed, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2SignedErrorMessage")]
        [Display(Name = "RoundOff", ResourceType = typeof(UIResources))]
        public decimal? RoundOff { get; set; }
        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get; set; }
        public byte TaxRateTypeKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "AmountPaid", ResourceType = typeof(UIResources))]
        public decimal? AmountPaid { get; set; }


        public decimal? TotalPaid { get; set; }

        public string VoucherNumber { get; set; }
        public int SerialNumber { get; set; }

        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }
    }
    public class PurchaseInvoiceDetailModel
    {
        public long RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "ExpenseType", ResourceType = typeof(UIResources))]
        public int ExpenseTypeKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Unit", ResourceType = typeof(UIResources))]
        public decimal? PurchasedUnit { get; set; }

        public byte? UnitOfMeasureKey { get; set; }

        [RequiredIfNot("PurchasedUnit", null, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Rate", ResourceType = typeof(UIResources))]
        public decimal? ExclusiveRate { get; set; }

        [RequiredIfNot("PurchasedUnit", null, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Rate", ResourceType = typeof(UIResources))]
        public decimal? InclusiveRate { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? ExclusiveAmount { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? InclusiveAmount { get; set; }

        [Display(Name = "CGST", ResourceType = typeof(UIResources))]
        public decimal? CGSTAmount { get; set; }
        public decimal? CGSTPer { get; set; }

        [Display(Name = "SGST", ResourceType = typeof(UIResources))]
        public decimal? SGSTAmount { get; set; }
        public decimal? SGSTPer { get; set; }

        [Display(Name = "IGST", ResourceType = typeof(UIResources))]
        public decimal? IGSTAmount { get; set; }


    }
}
