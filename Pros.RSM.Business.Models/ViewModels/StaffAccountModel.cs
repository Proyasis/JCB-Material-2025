using FoolProof.Core;
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class StaffAdvanceModel : BaseModel
    {
        public StaffAdvanceModel()
        {
            Staffs = new List<SelectListModel>();
        }
        public long RowKey { get; set; }

        public int StaffKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaymentDate", ResourceType = typeof(UIResources))]
        public DateTime? PaymentDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaidAmount", ResourceType = typeof(UIResources))]
        public decimal? PaidAmount { get; set; }

        [StringLength(1000, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }
        public List<SelectListModel> Staffs { get; set; }

    }

    public class StaffReceiptModel : BaseModel
    {
        public StaffReceiptModel()
        {
            StaffRepayments = new List<StaffRepaymentModel>();
            Staffs = new List<SelectListModel>();
        }

        public long RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Staff", ResourceType = typeof(UIResources))]
        public int StaffKey { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "ReceiptDate", ResourceType = typeof(UIResources))]
        public DateTime? ReceiptDate { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "AmountReceived", ResourceType = typeof(UIResources))]
        public decimal? AmountReceived { get; set; }

        [StringLength(1000, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }

        public bool IsAdvanceAutomatic { get; set; }

        public List<StaffRepaymentModel> StaffRepayments { get; set; }
        public List<SelectListModel> Staffs { get; set; }

    }
    public class StaffPaymentModel : BaseModel
    {
        public StaffPaymentModel()
        {
            StaffPayments = new List<StaffRepaymentModel>();
            Staffs = new List<SelectListModel>();
        }

        public long RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Staff", ResourceType = typeof(UIResources))]
        public int StaffKey { get; set; }


        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaymentDate", ResourceType = typeof(UIResources))]
        public DateTime? PaymentDate { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaidAmount", ResourceType = typeof(UIResources))]
        public decimal? AmountPaid { get; set; }

        [StringLength(1000, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }

        public bool IsAdvanceAutomatic { get; set; }

        public List<StaffRepaymentModel> StaffPayments { get; set; }
        public List<SelectListModel> Staffs { get; set; }

    }
    public class StaffRepaymentModel
    {
        public StaffRepaymentModel()
        {

        }

        public long RowKey { get; set; }

        public int StaffKey { get; set; }

        public byte StaffTransactionTypeKey { get; set; }
        public string StaffTransactionTypeName { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }

        public DateTime? PaymentDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get { return (TotalAmount ?? 0) - (PaidAmount ?? 0); } set { } }

        public long StaffAdvanceKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? AmountReceived { get; set; }

        public string Remarks { get; set; }

        public DateTime? CreatedDate { get; set; }
        public int DisplayOrder { get; set; }


    }

    //public class StaffWageModel : BaseModel, IPaginationModel
    //{
    //    public StaffWageModel()
    //    {
    //        OtherAmounts = new List<StaffOtherModel>();
    //        StaffWageDetails = new List<StaffWageDetailModel>();
    //        WageTypes = new List<WageTypeModel>();
    //        Staffs = new List<SelectListModel>();
    //        OtherAmountTypes = new List<SelectListModel>();
    //    }
    //    public long RowKey { get; set; }
    //    [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
    //    [Display(Name = "Staff", ResourceType = typeof(UIResources))]
    //    public int StaffKey { get; set; }
    //    public string StaffName { get; set; }

    //    [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
    //    [Display(Name = "FromDate", ResourceType = typeof(UIResources))]
    //    public DateTime? FromDate { get; set; }

    //    [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
    //    [GreaterThanOrEqualTo("FromDate", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "GreaterThanOrEqualToErrorMessage")]
    //    [Display(Name = "ToDate", ResourceType = typeof(UIResources))]
    //    public DateTime? ToDate { get; set; }


    //    [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
    //    [Display(Name = "Rate", ResourceType = typeof(UIResources))]
    //    public decimal? OverTimeRate { get; set; }
    //    [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
    //    [Display(Name = "Hours", ResourceType = typeof(UIResources))]
    //    public decimal? OverTimeHours { get; set; }
    //    [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
    //    [Display(Name = "Amount", ResourceType = typeof(UIResources))]
    //    public decimal? OverTimeAmount { get; set; }
    //    [Display(Name = "TotalWage", ResourceType = typeof(UIResources))]
    //    public decimal? TotalWage { get; set; }
    //    public decimal? StaffOldAmount { get; set; }
    //    [Display(Name = "BattaAmount", ResourceType = typeof(UIResources))]
    //    public decimal? BattaDue { get; set; }
    //    public decimal? PaidAmount { get; set; }
    //    public decimal? StaffOldBalance { get; set; }

    //    [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
    //    [Display(Name = "PaymentDate", ResourceType = typeof(UIResources))]
    //    public DateTime? PaymentDate { get; set; }

    //    [StringLength(200, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
    //    [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
    //    public string Remarks { get; set; }

    //    public List<StaffOtherModel> OtherAmounts { get; set; }
    //    public List<StaffWageDetailModel> StaffWageDetails { get; set; }
    //    public List<WageTypeModel> WageTypes { get; set; }
    //    public List<SelectListModel> Staffs { get; set; }
    //    public List<SelectListModel> OtherAmountTypes { get; set; }
    //    public long TotalRecords { get; set; }
    //    public int PageIndex { get; set; }
    //    public int PageSize { get; set; }
    //    public string SortBy { get; set; }
    //    public string SortOrder { get; set; }
    //}
    public class StaffWageDetailModel
    {
        public StaffWageDetailModel()
        {


        }
        public long RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "BasicWage", ResourceType = typeof(UIResources))]
        public decimal? BasicWage { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Remote("CheckWageTypeExists", "StaffDetails", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "WageType", ResourceType = typeof(UIResources))]
        public byte WageTypeKey { get; set; }
        public string WageTypeName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Unit", ResourceType = typeof(UIResources))]
        public decimal? WageUnit { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? TotalWage { get; set; }
        public bool IsAddition { get; set; }

        public decimal? BattaAmount { get; set; }

    }
    public class StaffSalaryModel : BaseModel, IPaginationModel
    {
        public StaffSalaryModel()
        {
            OtherAmounts = new List<StaffOtherModel>();
            OtherEarnings = new List<StaffOtherModel>();
            OtherDeductions = new List<StaffOtherModel>();
            StaffWageDetails = new List<StaffWageDetailModel>();
            WageTypes = new List<WageTypeModel>();
            SalaryTypes = new List<SelectListModel>();
            Staffs = new List<StaffDetailModel>();
            OtherAmountTypes = new List<SelectListModel>();

            StaffBattaPayments = new List<StaffBattaPaymentModel>();
            StaffAdvanceRepayments = new List<StaffRepaymentModel>();
            StaffReimbursements = new List<StaffReimbursementModel>();
        }
        public long RowKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Staff", ResourceType = typeof(UIResources))]
        public int StaffKey { get; set; }
        public string StaffName { get; set; }

        public int StaffDesignationKey { get; set; }

        public byte SalaryTypeKey { get; set; }
        public byte? SalaryMonthKey { get; set; }
        public short? SalaryYearKey { get; set; }
        public DateTime? SalaryMonth
        {
            get
            {
                return ((SalaryYearKey ?? 0) != 0 && (SalaryMonthKey ?? 0) != 0) ? new DateTime(SalaryYearKey ?? 0, SalaryMonthKey ?? 0, 01) : DateTimeUTC.Now.AddMonths(-1);
            }
            set
            {

            }
        }
        [Display(Name = "FromDate", ResourceType = typeof(UIResources))]
        public DateTime? FromDate { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [GreaterThanOrEqualTo("FromDate", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "GreaterThanOrEqualToErrorMessage")]
        [Display(Name = "ToDate", ResourceType = typeof(UIResources))]
        public DateTime? ToDate { get; set; }

        [RequiredIf("SalaryTypeKey", DbConstants.SalaryType.Salary, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "BasicSalary", ResourceType = typeof(UIResources))]
        public decimal? MonthlySalary { get; set; }

        public decimal? BaseWorkingDays { get; set; }

        [RequiredIf("SalaryTypeKey", DbConstants.SalaryType.Salary, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Integer, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "IntegerErrorMessage")]
        [Display(Name = "WorkingDays", ResourceType = typeof(UIResources))]
        public decimal? TotalWorkingDays { get; set; }

        [RequiredIf("SalaryTypeKey", DbConstants.SalaryType.Salary, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "DaysWorked", ResourceType = typeof(UIResources))]
        public decimal? NoOfDaysWorked { get; set; }

        [Display(Name = "NetSalary", ResourceType = typeof(UIResources))]
        public decimal? NetSalary { get; set; }

        [Display(Name = "TotalSalary", ResourceType = typeof(UIResources))]
        public decimal? TotalSalary { get; set; }


        [RegularExpression(RegularExpressionConstants.Decimal2Signed, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2SignedErrorMessage")]
        [Display(Name = "RoundOff", ResourceType = typeof(UIResources))]
        public decimal? RoundOff { get; set; }

        public decimal? StaffOldAmount { get; set; }
        [Display(Name = "BattaAmount", ResourceType = typeof(UIResources))]
        public decimal? BattaPaid { get; set; }

        public decimal? ReimbursePaid { get; set; }

        public decimal? AdvanceDeducted { get; set; }

        public decimal? LossOfPayAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Rate", ResourceType = typeof(UIResources))]
        public decimal? OverTimeRate { get; set; }
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Hours", ResourceType = typeof(UIResources))]
        public decimal? OverTimeHours { get; set; }
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? OverTimeAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "PaidAmount", ResourceType = typeof(UIResources))]
        public decimal? PaidAmount { get; set; }

        public decimal? TotalPaid { get; set; }

        public string OtherDetails { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "PaymentDate", ResourceType = typeof(UIResources))]
        public DateTime? PaymentDate { get; set; }
        public decimal? TotalAmount { get; set; }
        [StringLength(200, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }
        public byte? CashFlowTypeKey { get; set; }
        public bool IsBattaAutomatic { get; set; }
        public bool IsReimburseAutomatic { get; set; }
        public bool IsAdvanceAutomatic { get; set; }
        public List<StaffOtherModel> OtherAmounts { get { return OtherEarnings.Concat(OtherDeductions).ToList(); } set { } }
        public List<StaffOtherModel> OtherEarnings { get; set; }
        public List<StaffOtherModel> OtherDeductions { get; set; }
        public List<StaffWageDetailModel> StaffWageDetails { get; set; }
        public List<StaffBattaPaymentModel> StaffBattaPayments { get; set; }
        public List<StaffReimbursementModel> StaffReimbursements { get; set; }
        public List<StaffRepaymentModel> StaffAdvanceRepayments { get; set; }
        public List<SelectListModel> OtherAmountTypes { get; set; }
        public List<StaffDetailModel> Staffs { get; set; }
        public List<WageTypeModel> WageTypes { get; set; }
        public List<SelectListModel> SalaryTypes { get; set; }
        public decimal? TotalEarnings { get; set; }
        public decimal? TotalDeductions { get; set; }
        public long TotalRecords { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }

    }
    public class StaffOtherModel
    {
        public long RowKey { get; set; }

        [RequiredIfNotEmpty("OtherAmount", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "OtherCharge", ResourceType = typeof(UIResources))]
        [Remote("CheckOtherAmountTypeExists", "StaffAccount", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        public int? OtherAmountTypeKey { get; set; }
        public string OtherAmountTypeName { get; set; }

        [RequiredIfNotEmpty("OtherAmountTypeKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? OtherAmount { get; set; }

        public bool IsAddition { get; set; }
    }

    public class StaffBattaPaymentModel
    {
        public StaffBattaPaymentModel()
        {

        }

        public long RowKey { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }

        public DateTime? PaymentDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get { return (TotalAmount ?? 0) - (PaidAmount ?? 0); } set { } }

        public long TripKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? AmountPaid { get; set; }

        public string Remarks { get; set; }

        public string TripNumber { get; set; }

        public DateTime? TripDate { get; set; }


    }
    public class StaffReimbursementModel
    {
        public StaffReimbursementModel()
        {

        }

        public long RowKey { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? PaidAmount { get; set; }

        public DateTime? PaymentDate { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get { return (TotalAmount ?? 0) - (PaidAmount ?? 0); } set { } }
        public string ExpenseTypeName { get; set; }
        public long ExpenseKey { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? AmountPaid { get; set; }

        public string Remarks { get; set; }

        public bool IsPayment { get; set; }

    }
}
