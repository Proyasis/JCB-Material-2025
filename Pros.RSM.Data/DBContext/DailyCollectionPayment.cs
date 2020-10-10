using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class DailyCollectionPayment
    {
        public long RowKey { get; set; }
        public long DailyCollectionKey { get; set; }
        public long SupplierPaymentKey { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual DailyCollection DailyCollectionKeyNavigation { get; set; }
        public virtual SupplierPayment SupplierPaymentKeyNavigation { get; set; }
    }
}
