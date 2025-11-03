using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Trip
    {
        public Trip()
        {
            Expense = new HashSet<Expense>();
            InvoiceDetail = new HashSet<InvoiceDetail>();
            StaffBattaPayment = new HashSet<StaffBattaPayment>();
            TripOtherCharge = new HashSet<TripOtherCharge>();
            TripReceipt = new HashSet<TripReceipt>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public int VehicleKey { get; set; }
        public int DriverKey { get; set; }
        public int? CleanerKey { get; set; }
        public byte CustomerTypeKey { get; set; }
        public long? CustomerKey { get; set; }
        public string OneTimeCustomerName { get; set; }
        public string OneTimeCustomerPhone { get; set; }
        public string OneTimeCustomerAddress { get; set; }
        public long? SiteKey { get; set; }
        public DateTime? StartDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public DateTime? EndDate { get; set; }
        public TimeSpan? EndTime { get; set; }
        public decimal? MeterStart { get; set; }
        public decimal? MeterEnd { get; set; }
        public byte RentTypeKey { get; set; }
        public decimal? RentUnit { get; set; }
        public decimal? RentAmount { get; set; }
        public decimal? RentTotal { get; set; }
        public decimal? AdditionalAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? DriverBatta { get; set; }
        public decimal? CleanerBatta { get; set; }
        public decimal? OtherCharges { get; set; }
        public decimal? Discount { get; set; }
        public decimal? RoundOff { get; set; }
        public decimal? DueAmount { get; set; }
        public string Remarks { get; set; }
        public byte TripStatusKey { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public long? ReceiptKey { get; set; }
        public DateTime? TripDate { get; set; }
        public decimal? RentWithGst { get; set; }
        public decimal? RentWithGsttotal { get; set; }
        public decimal? Cgstper { get; set; }
        public decimal? Cgstamount { get; set; }
        public decimal? Sgstper { get; set; }
        public decimal? Sgstamount { get; set; }
        public decimal? Igstper { get; set; }
        public decimal? Igstamount { get; set; }
     

        public string TotalMaterialAmount { get; set; }
        public decimal? CessPer { get; set; }
        public decimal? CessAmount { get; set; }
        public byte? TaxRateTypeKey { get; set; }
        public long? TripSerialNumber { get; set; }
        public string TripNumber { get; set; }
        public long? SerialNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public bool? IsDriverBattaClear { get; set; }
        public bool? IsCleanerBattaClear { get; set; }
        public decimal? CustomerOldBalance { get; set; }
        public byte? OneTimeCustomerStateKey { get; set; }
        public string OneTimeCustomerGstinnumber { get; set; }
        public string OneTimeCustomerSiteName { get; set; }
        public long? MaterialTypeKey { get; set; }
        public long? MaterialUnitTypeKey { get; set; }
        public bool? IsBattaIncluded { get; set; }
        public byte? DriverBattaTypeKey { get; set; }
        public decimal? DriverBattaUnit { get; set; }
        public byte? CleanerBattaTypeKey { get; set; }
        public decimal? CleanerBattaUnit { get; set; }
        public DateTime? TripEndDate { get; set; }
        public bool? IsAllocated { get; set; }
        public long? GstmasterKey { get; set; }
     

        public string  Amount { get; set; }
        public string TotalUnit { get; set; }

  
  

        public virtual StaffDetails CleanerKeyNavigation { get; set; }
        public virtual Customer CustomerKeyNavigation { get; set; }
        public virtual CustomerType CustomerTypeKeyNavigation { get; set; }
        public virtual StaffDetails DriverKeyNavigation { get; set; }
        public virtual Gstmaster GstmasterKeyNavigation { get; set; }
        public virtual State OneTimeCustomerStateKeyNavigation { get; set; }
        public virtual CustomerReceipt ReceiptKeyNavigation { get; set; }
        public virtual RentType RentTypeKeyNavigation { get; set; }
        public virtual Site SiteKeyNavigation { get; set; }
        public virtual TripStatus TripStatusKeyNavigation { get; set; }
        public virtual Vehicle VehicleKeyNavigation { get; set; }
        public virtual ICollection<Expense> Expense { get; set; }
        public virtual ICollection<InvoiceDetail> InvoiceDetail { get; set; }
        public virtual ICollection<StaffBattaPayment> StaffBattaPayment { get; set; }
        public virtual ICollection<TripOtherCharge> TripOtherCharge { get; set; }
        public virtual ICollection<TripReceipt> TripReceipt { get; set; }
    }
}
