using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffAdvance
    {
        public StaffAdvance()
        {
            StaffRepayment = new HashSet<StaffRepayment>();
        }

        public long RowKey { get; set; }
        public int StaffKey { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal AdvanceAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual StaffDetails StaffKeyNavigation { get; set; }
        public virtual ICollection<StaffRepayment> StaffRepayment { get; set; }
    }
}
