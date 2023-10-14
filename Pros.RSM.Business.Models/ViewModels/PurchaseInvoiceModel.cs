using FoolProof.Core;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class PurchaseInvoiceModel : BaseModel
    {
        public PurchaseInvoiceModel()
        {
            PurchaseInvoiceDetails = new List<PurchaseInvoiceDetailModel>();
            Suppliers = new List<SelectListModel>();
            ExpenseTypes = new List<SelectListModel>();
            States = new List<SelectListModel>();
            UnitOfMeasures = new List<UnitOfMeasureModel>();
            SupplierTypes = new List<SelectListModel>();
            TaxRateTypes = new List<SelectListModel>();
            Staffs = new List<SelectListModel>();
            Vehicles = new List<SelectListModel>();
        }
        public long RowKey { get; set; }

        public byte? CompanyStateKey { get; set; }

        [Display(Name = "BillNumber", ResourceType = typeof(UIResources))]
        public string InvoiceNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "BillDate", ResourceType = typeof(UIResources))]
        public DateTime? InvoiceDate { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "SupplierType", ResourceType = typeof(UIResources))]
        public byte SupplierTypeKey { get; set; }

        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RequiredIf("SupplierTypeKey", DbConstants.CustomerType.Regular, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Supplier", ResourceType = typeof(UIResources))]
        public long? SupplierKey { get; set; }

        //[RequiredIf("SupplierKey", null, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RequiredIf("SupplierTypeKey", DbConstants.CustomerType.OneTime, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [StringLength(50, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "SupplierName", ResourceType = typeof(UIResources))]
        public string SupplierName { get; set; }

        [RegularExpression(RegularExpressionConstants.MobileNumber, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "PhoneNumberExpressionErrorMessage")]
        [StringLength(20, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "PhoneNo", ResourceType = typeof(UIResources))]
        public string SupplierPhone { get; set; }

        [StringLength(500, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Address", ResourceType = typeof(UIResources))]
        public string SupplierAddress { get; set; }
        public bool IsRegistered { get; set; }

        [RequiredIfTrue("IsGSTIN", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "State", ResourceType = typeof(UIResources))]
        public byte? SupplierStateKey { get; set; }

        [RegularExpression(RegularExpressionConstants.GSTIN, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "GSTINUIN", ResourceType = typeof(UIResources))]
        public string GSTINNumber { get; set; }

        [Display(Name = "TaxableAmount", ResourceType = typeof(UIResources))]
        public decimal? TaxableAmount { get; set; }
        [Display(Name = "NonTaxableAmount", ResourceType = typeof(UIResources))]
        public decimal? NonTaxableAmount { get; set; }

        [Display(Name = "GST", ResourceType = typeof(UIResources))]
        public decimal? GSTAmount { get; set; }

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

        [StringLength(250, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }
        public int ItemCount { get; set; }
        public bool IsGSTIN { get { return DbConstants.User.IsGSTIN; } set { } }
        public byte CashFlowTypeKey { get; set; }
        public string OtherDetails { get; set; }


        [Display(Name = "Reimburse", ResourceType = typeof(UIResources))]
        public bool IsSpentByStaff { get; set; }

        [RequiredIf("IsSpentByStaff", true, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "SpendBy", ResourceType = typeof(UIResources))]
        public int? SpentByStaffKey { get; set; }
        public bool IsReimbursed { get; set; }
        public List<PurchaseInvoiceDetailModel> PurchaseInvoiceDetails { get; set; }
        public List<SelectListModel> SupplierTypes { get; set; }
        public List<SelectListModel> Suppliers { get; set; }
        public List<SelectListModel> ExpenseTypes { get; set; }
        public List<SelectListModel> States { get; set; }
        public List<SelectListModel> Staffs { get; set; }
        public List<UnitOfMeasureModel> UnitOfMeasures { get; set; }
        public List<SelectListModel> TaxRateTypes { get; set; }
        public List<SelectListModel> Vehicles { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public long TotalRecords { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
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
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? ExclusiveAmount { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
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
        public decimal? IGSTPer { get; set; }

        [StringLength(250, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }
        [RequiredIfTrue("IsVehicleExpense", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Vehicle", ResourceType = typeof(UIResources))]
        public int? VehicleKey { get; set; }
        public string VehicleName { get; set; }

        public bool IsVehicleExpense { get; set; }

    }
}
