using FoolProof.Core;
using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Models.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class TripModel : BaseModel, IPaginationModel
    {
        public TripModel()
        {
            CustomerTypes = new List<SelectListModel>();
            Customers = new List<SelectListModel>();
            Drivers = new List<SelectListModel>();
            Cleaners = new List<SelectListModel>();
            VehicleTypes = new List<SelectListModel>();
            //VehicleSubTypes = new List<SelectListModel>();
            Vehicles = new List<SelectListModel>();
            Sites = new List<SelectListModel>();
            TripStatuses = new List<SelectListModel>();
            TaxRateTypes = new List<SelectListModel>(0);
            RentTypes = new List<RentTypeModel>();
            OtherCharges = new List<TripOtherChargeModel>();
            TripExpenses = new List<ExpenseModel>();
            OtherChargeTypes = new List<SelectListModel>();
            States = new List<SelectListModel>();
            GSTMasters = new List<SelectListModel>();
            MaterialTypeDropdown = new List<SelectListModel>();  // Add this
            MaterialUnitTypeDropdown = new List<SelectListModel>();  // Add this

        }

        public long RowKey { get; set; }

        public List<CustomerAmountVM> CustomerAmounts { get; set; } = new List<CustomerAmountVM>();

        public byte? CompanyStateKey { get; set; }
        public string CompanyGSTIN { get; set; }
        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        //[Display(Name = "TripName", ResourceType = typeof(UIResources))]
        //public string TripName { get; set; }

        [Display(Name = "WorkNumber", ResourceType = typeof(UIResources))]
        public string TripNumber { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "WorkDate", ResourceType = typeof(UIResources))]
        public DateTime? TripDate { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "VehicleType", ResourceType = typeof(UIResources))]
        public byte VehicleTypeKey { get; set; }

        public byte MaterialTypeId { get; set; }
        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        //[Display(Name = "VehicleSubType", ResourceType = typeof(UIResources))]
        //public short VehicleSubTypeKey { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Vehicle", ResourceType = typeof(UIResources))]
        public int VehicleKey { get; set; }
        public string VehicleName { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }

        public string PhoneNumber1 { get; set; }
        public string EmailId { get; set; }
        public string CompanyLogo { get; set; }
        public string VehicleTypeName { get; set; }
        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "DriverOrOperator", ResourceType = typeof(UIResources))]
        public Int32 DriverKey { get; set; }
        public string DriverName { get; set; }

        //[Display(Name = "Driver", ResourceType = typeof(UIResources))]
        //public Int32? Driver2Key { get; set; }
        //public string Driver2Name { get; set; }

        [Display(Name = "Cleaner", ResourceType = typeof(UIResources))]
        public Int32? CleanerKey { get; set; }
        public string CleanerName { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "CustomerType", ResourceType = typeof(UIResources))]
        public byte CustomerTypeKey { get; set; }
        public string CustomerTypeName { get; set; }

        [Display(Name = "Customer", ResourceType = typeof(UIResources))]
        public Int64? CustomerKey { get; set; }



        [RequiredIf("CustomerKey", null, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "CustomerName", ResourceType = typeof(UIResources))]
        public string CustomerName { get; set; }

        //[RequiredIf("CustomerKey", null, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.MobileNumber, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "PhoneNumberExpressionErrorMessage")]
        [Remote("CheckMobileNumberExists", "Trip", AdditionalFields = "CustomerKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [StringLength(20, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "LengthErrorMessage")]
        [Display(Name = "CustomerPhone", ResourceType = typeof(UIResources))]
        public string CustomerPhone { get; set; }

        [RequiredIfTrue("IsGSTIN", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "State", ResourceType = typeof(UIResources))]
        public byte? CustomerStateKey { get; set; }
        public string CustomerStateName { get; set; }

        [RegularExpression(RegularExpressionConstants.GSTIN, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ValidExpressionErrorMessage")]
        [Display(Name = "GSTINUIN", ResourceType = typeof(UIResources))]
        public string GSTINNumber { get; set; }

        [Display(Name = "CustomerAddress", ResourceType = typeof(UIResources))]
        public string CustomerAddress { get; set; }

        public decimal? CustomerOldBalance { get; set; }



        //[Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "Site", ResourceType = typeof(UIResources))]
        public Int64? SiteKey { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Remote("CheckSiteNameExists", "Trip", AdditionalFields = "SiteKey,CustomerKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "SiteName", ResourceType = typeof(UIResources))]
        public string SiteName { get; set; }

        //[RequiredIf("SiteKey", null, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "SiteAddress", ResourceType = typeof(UIResources))]
        public string SiteAddress { get; set; }

        [RequiredIfNot("TripStatusKey", DbConstants.TripStatus.Pending, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "StartDate", ResourceType = typeof(UIResources))]
        public DateTime? StartDate { get; set; }
        //public DateTime?  StartTime { get; set; } //VP TO DO - Change the data type as Time

        [RequiredIf("TripStatusKey", DbConstants.TripStatus.Finished, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "EndDate", ResourceType = typeof(UIResources))]
        [GreaterThanOrEqualTo("StartDate", PassOnNull = true, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "StartEndDateRangeErrorMessage")]

        public DateTime? EndDate { get; set; }

        //public string EndTime { get; set; } //VP TO DO - Change the data type as Time
        [RequiredIfNot("TripStatusKey", DbConstants.TripStatus.Pending, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        //[Remote("CheckMeterStartExists", "Trip", AdditionalFields = "RowKey,VehicleKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "MeterStart", ResourceType = typeof(UIResources))]
        public decimal MeterStart { get; set; }


        [RequiredIf("TripStatusKey", DbConstants.TripStatus.Finished, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        //[Remote("CheckMeterEndExists", "Trip", AdditionalFields = "RowKey,VehicleKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        [Display(Name = "MeterEnd", ResourceType = typeof(UIResources))]
        public decimal? MeterEnd { get; set; }

        [RequiredIf("TripStatusKey", DbConstants.TripStatus.Finished, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "RentType", ResourceType = typeof(UIResources))]
        public byte RentTypeKey { get; set; }
        public string RentTypeName { get; set; }

        [RequiredIf("TripStatusKey", DbConstants.TripStatus.Finished, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Unit", ResourceType = typeof(UIResources))]
        public decimal? RentTypeUnit { get; set; }
        public decimal? RentWithGST { get; set; }

        

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Rate", ResourceType = typeof(UIResources))]
        public decimal? RentAmount { get; set; }

        [Required(ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Rate", ResourceType = typeof(UIResources))]
        public decimal? RentWithGSTAmount { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? RentTotal { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? RentWithGSTTotal { get; set; }
        public decimal? AdditionalAmount { get; set; }

        [RequiredIfNot("TaxRateTypeKey", DbConstants.TaxRateType.NoTax, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "GST", ResourceType = typeof(UIResources))]
        public long? GSTMasterKey { get; set; }
        public string GSTMasterName { get; set; }

        [Display(Name = "CGST", ResourceType = typeof(UIResources))]
        public decimal? CGSTAmount { get; set; }
        public decimal? CGSTPer { get; set; }

  

        [Display(Name = "SGST", ResourceType = typeof(UIResources))]
        public decimal? SGSTAmount { get; set; }
        public decimal? SGSTPer { get; set; }

        [Display(Name = "IGST", ResourceType = typeof(UIResources))]
        public decimal? IGSTAmount { get; set; }
        public decimal? IGSTPer { get; set; }

        [Display(Name = "Cess", ResourceType = typeof(UIResources))]
        public decimal? CessAmount { get; set; }
        public decimal? CessPer { get; set; }


        [Display(Name = "TotalAmount", ResourceType = typeof(UIResources))]
        public decimal? TotalAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2Signed, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2SignedErrorMessage")]
        [Display(Name = "RoundOff", ResourceType = typeof(UIResources))]
        public decimal? RoundOff { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Discount", ResourceType = typeof(UIResources))]
        public decimal? Discount { get; set; }

        [Display(Name = "DueAmount", ResourceType = typeof(UIResources))]
        public decimal? DueAmount { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "AmountReceived", ResourceType = typeof(UIResources))]
        public decimal? AmountReceived { get; set; }
        public long? MaterialTypeKey { get; set; } // selected value

        public long? MaterialUnitTypeKey { get; set; } // selected value

        public string MaterialTypeName { get; set; } // selected value

        public string UnitName { get; set; } // selected value
        public string Amount { get; set; }
        public string TotalUnit { get; set; }
        public List<SelectListModel> MaterialTypeDropdown { get; set; } // list of dropdown options
        public List<SelectListModel> MaterialUnitTypeDropdown { get; set; } // list of dropdown options
        public decimal? TotalReceived { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "BattaAmount", ResourceType = typeof(UIResources))]
        public decimal? DriverBatta { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "BattaAmount", ResourceType = typeof(UIResources))]
        public decimal? DriverBattaUnit { get; set; }

        public byte? DriverBattaTypeKey { get; set; }

        public bool IsDriverBattaClear { get; set; }

        //[RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        //[Display(Name = "BataAmount", ResourceType = typeof(UIResources))]
        //public decimal? Driver2Batta { get; set; }
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "BattaAmount", ResourceType = typeof(UIResources))]
        public decimal? CleanerBatta { get; set; }

        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "BattaAmount", ResourceType = typeof(UIResources))]
        public decimal? CleanerBattaUnit { get; set; }
        public byte? CleanerBattaTypeKey { get; set; }
        public bool IsCleanerBattaClear { get; set; }


        [Display(Name = "BattaIncludeAmount", ResourceType = typeof(UIResources))]
        public bool IsBattaIncluded { get; set; }

        public string OtherDetails { get; set; }
        //[RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        //[Display(Name = "OtherCharges", ResourceType = typeof(UIResources))]
        //public string OtherChargeText { get; set; }
        //[RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        //[Display(Name = "Amount", ResourceType = typeof(UIResources))]
        //public decimal? OtherCharges { get; set; }

        [Display(Name = "Remarks", ResourceType = typeof(UIResources))]
        public string Remarks { get; set; }
        public byte TripStatusKey { get; set; }
     

  public string TotalMaterialAmount { get; set; }
        public byte TaxRateTypeKey { get; set; }

        public byte TripScheduleStatusKey { get; set; }
        public string TripStatusName { get; set; }
        public bool IsMinimum { get; set; }
        public bool ShowMeterReading { get; set; }
        public bool IsAmountDisabled { get; set; }
        public int? AmountCreatedBy { get; set; }
        public byte? CashFlowTypeKey { get; set; }
        public bool IsGSTIN { get { return DbConstants.User.IsGSTIN; } set { } }
        public long SerialNumber { get; set; }
        [Display(Name = "InvoiceNumber", ResourceType = typeof(UIResources))]
        public string InvoiceNumber { get; set; }

        [RequiredIfNotEmpty("InvoiceNumber", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [Display(Name = "InvoiceDate", ResourceType = typeof(UIResources))]

        public DateTime? InvoiceDate { get; set; }

        public bool IsAllocated { get; set; }
        public long? ReceiptKey { get; set; }
        public bool IsDueOnly { get; set; }
        public List<SelectListModel> CustomerTypes { get; set; }
        public List<SelectListModel> Customers { get; set; }
        public List<SelectListModel> Drivers { get; set; }
        public List<SelectListModel> Cleaners { get; set; }
        public List<SelectListModel> Vehicles { get; set; }
        public List<SelectListModel> VehicleTypes { get; set; }

        public List<SelectListModel> MaterialTypes { get; set; }
        //public List<SelectListModel> VehicleSubTypes { get; set; }
        public List<SelectListModel> Sites { get; set; }
        public List<SelectListModel> TripStatuses { get; set; }
        public List<SelectListModel> TaxRateTypes { get; set; }
        public List<RentTypeModel> RentTypes { get; set; }
        public List<SelectListModel> OtherChargeTypes { get; set; }
        public List<TripOtherChargeModel> OtherCharges { get; set; }
        public List<ExpenseModel> TripExpenses { get; set; }
        public List<SelectListModel> States { get; set; }
        public List<SelectListModel> BattaTypes { get; set; }
        public List<SelectListModel> Sitkey { get; set; }
        public List<SelectListModel> GSTMasters { get; set; }

        [Display(Name = "FromDate", ResourceType = typeof(UIResources))]
        public DateTime? FromDate { get; set; }
        [Display(Name = "ToDate", ResourceType = typeof(UIResources))]
        public DateTime? ToDate { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public long RowNumber { get; set; }
        public string SortBy { get; set; }
        public string SortOrder { get; set; }
        public long TotalRecords { get; set; }
        public long StartedCount { get; set; }
        public long TodayCount { get; set; }
        public long TomorrowCount { get; set; }
        public long UpcomingCount { get; set; }
        public long PendingCount { get; set; }
        public long HistoryCount { get; set; }



    }
    public class TripOtherChargeModel
    {
        public long RowKey { get; set; }

        [Display(Name = "OtherCharge", ResourceType = typeof(UIResources))]
        [Remote("CheckOtherChargeExists", "Trip", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "ExistErrorMessage")]
        public int? OtherChargeKey { get; set; }
        public string OtherChargeName { get; set; }

        [RequiredIfNotEmpty("OtherChargeKey", ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "RequiredErrorMessage")]
        [RegularExpression(RegularExpressionConstants.Decimal2, ErrorMessageResourceType = typeof(ModelResources), ErrorMessageResourceName = "Decimal2ErrorMessage")]
        [Display(Name = "Amount", ResourceType = typeof(UIResources))]
        public decimal? OtherChargeAmount { get; set; }
    }

    public class CustomerAmountVM
    {
        public string CustomerName { get; set; }
        public string TotalMaterialAmount { get; set; }

        public string UnitName { get; set; }

        public string Amount { get; set; }
        public DateTime? TripDate { get; set; }
        public string MaterialTypeName { get; set; }
        public string VehicleName { get; set; }
        public string SiteName { get; set; }
        public string VehicleTypeName { get; set; }
        public string TotalUnit { get; set; }
    }
}
