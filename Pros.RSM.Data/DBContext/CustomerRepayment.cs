using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class CustomerRepayment
    {
        public long RowKey { get; set; }
        public long? ReceiptKey { get; set; }
        public long? AdvanceKey { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal PaidAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public long? CustomerPaymentKey { get; set; }

        public virtual CustomerReceipt AdvanceKeyNavigation { get; set; }
        public virtual CustomerPayment CustomerPaymentKeyNavigation { get; set; }
        public virtual CustomerReceipt ReceiptKeyNavigation { get; set; }
    }
}
