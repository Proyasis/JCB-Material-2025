using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffOpening
    {
        public long RowKey { get; set; }
        public int StaffKey { get; set; }
        public DateTime OpeningDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual StaffDetails StaffKeyNavigation { get; set; }
    }
}
