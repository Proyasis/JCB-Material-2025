using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class SupplierRepayment
    {
        public long RowKey { get; set; }
        public long? PaymentKey { get; set; }
        public long? AdvanceKey { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal PaidAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public long? SupplierReceiptKey { get; set; }

        public virtual SupplierPayment AdvanceKeyNavigation { get; set; }
        public virtual SupplierPayment PaymentKeyNavigation { get; set; }
    }
}
