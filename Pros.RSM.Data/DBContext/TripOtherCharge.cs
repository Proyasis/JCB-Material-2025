using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class TripOtherCharge
    {
        public long RowKey { get; set; }
        public long TripKey { get; set; }
        public int OtherChargeKey { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual OtherCharge OtherChargeKeyNavigation { get; set; }
        public virtual Trip TripKeyNavigation { get; set; }
    }
}
