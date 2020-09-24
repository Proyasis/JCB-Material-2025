using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffBattaPayment
    {
        public long RowKey { get; set; }
        public long TripKey { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal PaidAmount { get; set; }
        public long? StaffSalaryKey { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public long? StaffPaymentKey { get; set; }
        public int? StaffKey { get; set; }
        public long? ReceiptKey { get; set; }

        public virtual CustomerReceipt ReceiptKeyNavigation { get; set; }
        public virtual StaffDetails StaffKeyNavigation { get; set; }
        public virtual StaffPayment StaffPaymentKeyNavigation { get; set; }
        public virtual StaffSalary StaffSalaryKeyNavigation { get; set; }
        public virtual Trip TripKeyNavigation { get; set; }
    }
}
