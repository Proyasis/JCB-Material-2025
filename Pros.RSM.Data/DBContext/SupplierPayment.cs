using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class SupplierPayment
    {
        public SupplierPayment()
        {
            DailyCollectionPayment = new HashSet<DailyCollectionPayment>();
            PurchaseInvoice = new HashSet<PurchaseInvoice>();
            PurchaseInvoicePayment = new HashSet<PurchaseInvoicePayment>();
            StaffReimbursement = new HashSet<StaffReimbursement>();
            SupplierRepaymentAdvanceKeyNavigation = new HashSet<SupplierRepayment>();
            SupplierRepaymentPaymentKeyNavigation = new HashSet<SupplierRepayment>();
        }

        public long RowKey { get; set; }
        public long? SupplierKey { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal DueAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public decimal? AdvanceAdjusted { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool? IsDeductionAutomatic { get; set; }
        public bool? IsCleared { get; set; }
        public int? SpentByStaffKey { get; set; }
        public bool? IsSpentByStaff { get; set; }

        public virtual StaffDetails SpentByStaffKeyNavigation { get; set; }
        public virtual Supplier SupplierKeyNavigation { get; set; }
        public virtual ICollection<DailyCollectionPayment> DailyCollectionPayment { get; set; }
        public virtual ICollection<PurchaseInvoice> PurchaseInvoice { get; set; }
        public virtual ICollection<PurchaseInvoicePayment> PurchaseInvoicePayment { get; set; }
        public virtual ICollection<StaffReimbursement> StaffReimbursement { get; set; }
        public virtual ICollection<SupplierRepayment> SupplierRepaymentAdvanceKeyNavigation { get; set; }
        public virtual ICollection<SupplierRepayment> SupplierRepaymentPaymentKeyNavigation { get; set; }
    }
}
