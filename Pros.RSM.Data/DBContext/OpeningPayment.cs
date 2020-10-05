using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class OpeningPayment
    {
        public long RowKey { get; set; }
        public long SupplierOpeningKey { get; set; }
        public long? PaymentKey { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal? Discount { get; set; }
        public decimal PaidAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual StaffPayment PaymentKeyNavigation { get; set; }
        public virtual SupplierOpening SupplierOpeningKeyNavigation { get; set; }
    }
}
