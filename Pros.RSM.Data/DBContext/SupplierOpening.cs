using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class SupplierOpening
    {
        public SupplierOpening()
        {
            OpeningPayment = new HashSet<OpeningPayment>();
        }

        public long RowKey { get; set; }
        public long SupplierKey { get; set; }
        public DateTime OpeningDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Supplier SupplierKeyNavigation { get; set; }
        public virtual ICollection<OpeningPayment> OpeningPayment { get; set; }
    }
}
