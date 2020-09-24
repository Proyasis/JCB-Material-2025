using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class CustomerOpening
    {
        public CustomerOpening()
        {
            OpeningReceipt = new HashSet<OpeningReceipt>();
        }

        public long RowKey { get; set; }
        public long CustomerKey { get; set; }
        public DateTime OpeningDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Customer CustomerKeyNavigation { get; set; }
        public virtual ICollection<OpeningReceipt> OpeningReceipt { get; set; }
    }
}
