using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class CustomerReceipt
    {
        public CustomerReceipt()
        {
            CustomerRepaymentAdvanceKeyNavigation = new HashSet<CustomerRepayment>();
            CustomerRepaymentReceiptKeyNavigation = new HashSet<CustomerRepayment>();
            DailyCollectionDetail = new HashSet<DailyCollectionDetail>();
            OpeningReceipt = new HashSet<OpeningReceipt>();
            StaffBattaPayment = new HashSet<StaffBattaPayment>();
            Trip = new HashSet<Trip>();
            TripReceipt = new HashSet<TripReceipt>();
        }

        public long RowKey { get; set; }
        public DateTime ReceiptDate { get; set; }
        public long? CustomerKey { get; set; }
        public decimal DueAmount { get; set; }
        public decimal AmountReceived { get; set; }
        public decimal BalanceAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool? IsCleared { get; set; }
        public decimal? CustomerOldBalance { get; set; }
        public bool? IsDeductionAutomatic { get; set; }
        public decimal? AdvanceAdjusted { get; set; }
        public decimal? AdvanceAmount { get; set; }

        public virtual Customer CustomerKeyNavigation { get; set; }
        public virtual ICollection<CustomerRepayment> CustomerRepaymentAdvanceKeyNavigation { get; set; }
        public virtual ICollection<CustomerRepayment> CustomerRepaymentReceiptKeyNavigation { get; set; }
        public virtual ICollection<DailyCollectionDetail> DailyCollectionDetail { get; set; }
        public virtual ICollection<OpeningReceipt> OpeningReceipt { get; set; }
        public virtual ICollection<StaffBattaPayment> StaffBattaPayment { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
        public virtual ICollection<TripReceipt> TripReceipt { get; set; }
    }
}
