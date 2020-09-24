using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffDetailsWage
    {
        public long RowKey { get; set; }
        public int StaffKey { get; set; }
        public byte WageTypeKey { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual StaffDetails StaffKeyNavigation { get; set; }
        public virtual WageType WageTypeKeyNavigation { get; set; }
    }
}
